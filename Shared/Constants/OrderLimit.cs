namespace Shared.Constants;

// Giới hạn order dùng chung. Server (MessageRouter.OrderAsync) và Client (ValidationHelper) phải khớp nhau.
public static class OrderLimits
{
    public const int MaxItemsPerOrder = 100;    // số dòng món tối đa trong 1 lần gửi
    public const int MaxQuantity = 100;         // số lượng tối đa của 1 dòng
    public const int MaxNoteLength = 300;       // độ dài ghi chú tối đa
}