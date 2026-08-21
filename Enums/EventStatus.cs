namespace MiniEventTicketing.Enums;

public enum EventStatus
{
    Published = 1,   // Đang mở bán (khớp với số 1 trong Database)
    Cancelled = 2,   // Đã hủy (khớp với số 2 trong Database)
    Completed = 3    // Hết hạn / Đã hoàn thành (khớp với số 3 trong Database)
}