namespace Shared.DTOs.Table;

public sealed record TableLockRequest(List<int> TableIds);

// Khóa đang có trên Server. Client ẩn khóa khi ExpiresAt đã qua.
public sealed record TableLockDto(int TableId, int HolderUserId, DateTime ExpiresAt);

public sealed record MergeTablesRequest(int SourceTableId, int TargetTableId);

// DetailIds = OrderDetailId của các dòng món chuyển sang bàn đích
public sealed record SplitTableRequest(int SourceTableId, int TargetTableId, List<int> DetailIds);