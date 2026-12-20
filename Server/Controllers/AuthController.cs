using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using Server.Security;
using Server.Services.Auth;
using Shared.DTOs.Auth;
using Shared.Enums;
using Shared.DTOs.Common;
using System.Security.Claims;

namespace Server.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(AuthService auth) : ControllerBase
{
    // =========================== Login ===============================
    // POST /api/auth/login
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(
    [FromBody] LoginRequest request,
    [FromServices] LoginThrottle throttle,
    CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrEmpty(request.Password))
            return BadRequest(new ErrorResponse("Vui lòng nhập tài khoản và mật khẩu."));

        if (request.Username.Length > 50 || request.Password.Length > 128)
            return BadRequest(new ErrorResponse("Dữ liệu không hợp lệ."));

        // Task 26: đang bị khóa thì từ chối luôn, không kiểm tra mật khẩu
        string key = LoginThrottle.Key(HttpContext.Connection.RemoteIpAddress?.ToString(), request.Username);
        if (throttle.IsLocked(key, out var left))
            return StatusCode(StatusCodes.Status429TooManyRequests,
                new ErrorResponse($"Đăng nhập sai quá nhiều lần. Thử lại sau {Math.Ceiling(left.TotalMinutes)} phút."));

        var result = await auth.LoginAsync(request, ct);
        if (result is null)
        {
            throttle.RecordFailure(key);
            return Unauthorized(new ErrorResponse("Sai tài khoản hoặc mật khẩu."));
        }

        throttle.RecordSuccess(key);
        return Ok(result);
    }

    // GET /api/auth/me
    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<UserDto>> Me(CancellationToken ct)
    {
        if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int id))
            return Unauthorized();

        var dto = await auth.GetCurrentUserAsync(id, ct);
        return dto is null ? Unauthorized() : Ok(dto);
    }


    // ================== Register =========================
    // POST /api/auth/register
    // Cho phép người dùng chưa đăng nhập đăng ký tài khoản.
    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<ActionResult<UserDto>> Register([FromBody] RegisterRequest request, CancellationToken ct)
    {
        string? error = ValidateRegister(request);

        if (error is not null)
            return BadRequest(new ErrorResponse(error));

        // Chỉ Admin đang đăng nhập mới được chọn vai trò; người lạ chỉ được đăng ký Khách hàng
        if (!User.IsInRole("Admin") && request.Role != UserRole.Customer)
            return StatusCode(StatusCodes.Status403Forbidden,
                new ErrorResponse("Chỉ Admin mới được tạo tài khoản với vai trò này."));

        var (user, code) = await auth.RegisterAsync(request, ct);

        return code switch
        {
            ErrorCode.None => StatusCode(StatusCodes.Status201Created, user),

            ErrorCode.Conflict => Conflict(new ErrorResponse("Tên tài khoản hoặc email đã tồn tại.")),

            _ => StatusCode(StatusCodes.Status500InternalServerError, new ErrorResponse("Không thể tạo tài khoản."))
        };
    }

    // Kiểm tra dữ liệu đầu vào. Trả về thông báo lỗi.
    private static string? ValidateRegister(RegisterRequest r)
    {
        if (string.IsNullOrWhiteSpace(r.Username) || 
            string.IsNullOrWhiteSpace(r.DisplayName) || 
            string.IsNullOrEmpty(r.Password))
            return "Vui lòng nhập đầy đủ thông tin.";

        string username = r.Username.Trim();
        if (username.Length is < 3 or > 50 ||
            !username.All(c => char.IsAsciiLetterOrDigit(c) || c is '.' or '_' or '-'))
            return "Tài khoản dài 3–50 ký tự, chỉ gồm chữ, số, '.', '_', '-'.";

        if (r.DisplayName.Trim().Length > 100)
            return "Tên hiển thị tối đa 100 ký tự.";

        if (r.Password.Contains(username, StringComparison.OrdinalIgnoreCase))
            return "Mật khẩu không được chứa tên tài khoản.";

        if (!IsStrongPassword(r.Password, out string? passwordError))
            return passwordError;

        if (!Enum.IsDefined(r.Role))
            return "Vai trò không hợp lệ.";

        if (!string.IsNullOrWhiteSpace(r.Email) && !IsValidEmail(r.Email))
            return "Email không hợp lệ.";

        return null;
    }

    // Kiểm tra độ mạnh mật khẩu. Trả true nếu hợp lệ.
    private static bool IsStrongPassword(string password, out string? error)
    {
        error = null;

        if (password.Length is < 8 or > 128)
            error = "Mật khẩu dài 8–128 ký tự.";
        else if (!password.Any(char.IsAsciiLetterUpper))
            error = "Mật khẩu phải có ít nhất 1 chữ in hoa (A–Z).";
        else if (!password.Any(char.IsAsciiLetterLower))
            error = "Mật khẩu phải có ít nhất 1 chữ thường (a–z).";
        else if (!password.Any(char.IsAsciiDigit))
            error = "Mật khẩu phải có ít nhất 1 chữ số (0–9).";
        else if (!password.Any(c => char.IsAscii(c) && !char.IsAsciiLetterOrDigit(c) && !char.IsWhiteSpace(c)))
            error = "Mật khẩu phải có ít nhất 1 ký tự đặc biệt (ví dụ: ! @ # $ % ^ & *).";
        else if (password.Any(char.IsWhiteSpace))
            error = "Mật khẩu không được chứa khoảng trắng.";

        return error is null;
    }


    // ============================== Forgot password =================================
    // POST /api/auth/forgot-password  — Bước 1: gửi OTP qua email
    [AllowAnonymous]
    [HttpPost("forgot-password")]
    public async Task<ActionResult<MessageResponse>> ForgotPassword([FromBody] ForgotPasswordRequest request, CancellationToken ct)
    {
        if (!IsValidEmail(request.Email))
            return BadRequest(new ErrorResponse("Email không hợp lệ."));

        await auth.RequestPasswordResetAsync(request.Email, ct);

        // Thong bao chung
        return Ok(new MessageResponse("Nếu email tồn tại trong hệ thống, mã OTP đã được gửi. Mã có hiệu lực 5 phút."));
    }

    // POST /api/auth/verify-otp  — Bước 2: xác thực OTP, nhận ResetToken
    [AllowAnonymous]
    [HttpPost("verify-otp")]
    public async Task<ActionResult<VerifyOtpResponse>> VerifyOtp([FromBody] VerifyOtpRequest request, CancellationToken ct)
    {
        if (!IsValidEmail(request.Email) || request.Otp is not { Length: 6 } || !request.Otp.All(char.IsAsciiDigit))
            return BadRequest(new ErrorResponse("Dữ liệu không hợp lệ."));

        var token = await auth.VerifyOtpAsync(request.Email, request.Otp, ct);
        return token is null
            ? BadRequest(new ErrorResponse("Mã OTP không đúng hoặc đã hết hạn."))
            : Ok(new VerifyOtpResponse(token));
    }

    // POST /api/auth/reset-password  — Bước 3: đặt mật khẩu mới bằng ResetToken
    [AllowAnonymous]
    [HttpPost("reset-password")]
    public async Task<ActionResult<MessageResponse>> ResetPassword([FromBody] ResetPasswordRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.ResetToken) || request.ResetToken.Length > 100)
            return BadRequest(new ErrorResponse("Dữ liệu không hợp lệ."));

        if (!IsStrongPassword(request.NewPassword, out string? passwordError))
            return BadRequest(new ErrorResponse(passwordError!));

        bool ok = await auth.ResetPasswordAsync(request.ResetToken, request.NewPassword, ct);
        return ok
            ? Ok(new MessageResponse("Đặt lại mật khẩu thành công. Hãy đăng nhập lại."))
            : BadRequest(new ErrorResponse("Phiên đặt lại mật khẩu không hợp lệ hoặc đã hết hạn."));
    }

    // Kiểm tra định dạng email cơ bản
    private static bool IsValidEmail(string? email)
        => !string.IsNullOrWhiteSpace(email) && email.Length <= 100 && System.Net.Mail.MailAddress.TryCreate(email, out _);


    // ============================== Logout =================================
    // POST /api/auth/logout
    [Authorize]
    [HttpPost("logout")]
    public ActionResult<MessageResponse> Logout([FromServices] TokenBlacklist blacklist)
    {
        string header = Request.Headers.Authorization.ToString();
        if (header.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            var jwt = new JsonWebTokenHandler().ReadJsonWebToken(header["Bearer ".Length..]);
            if (!string.IsNullOrEmpty(jwt.Id))
                blacklist.Revoke(jwt.Id, jwt.ValidTo);
        }
        return Ok(new MessageResponse("Đã đăng xuất."));
    }
}