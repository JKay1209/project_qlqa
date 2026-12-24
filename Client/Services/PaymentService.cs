using Shared.DTOs.Payment;

namespace Client.Services
{
    // Gọi API thanh toán của Server (Task 22).
    internal class PaymentService : ApiService
    {
        public Task<LoyaltyBalance> BalanceAsync(string phone)
            => PostAsync<LoyaltyBalance>("api/loyalty/balance", phone, default);

        public Task<LoyaltyBalance> RedeemAsync(RewardRequest request)
            => PostAsync<LoyaltyBalance>("api/loyalty/redeem", request, default);

        public Task<InvoiceDto> GetInvoiceAsync(int orderId, CancellationToken ct = default)
            => GetAsync<InvoiceDto>($"api/payments/order/{orderId}/invoice", ct);

        public Task<VietQrDto> GetVietQrAsync(int orderId, CancellationToken ct = default)
            => GetAsync<VietQrDto>($"api/payments/order/{orderId}/vietqr", ct);

        public Task<PaymentResult> PayAsync(PaymentRequest request, CancellationToken ct = default)
            => PostAsync<PaymentResult>("api/payments", request, ct);
    }
}
