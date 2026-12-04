
using RealEstate.Models;

namespace RealEstate.Helpers
{
    public static class OrderStatusHelper
    {
        public static string GetName(int status)
        {
            return status switch
            {
                0 => "Chờ xác nhận",
                1 => "Đã xác nhận",
                2 => "Đã đặt cọc",
                3 => "Hoàn thành",
                4 => "Đã hủy",
                _ => "Không xác định"
            };
        }

        public static string GetCssClass(int status)
        {
            return status switch
            {
                0 => "pending",
                1 => "confirmed",
                2 => "deposited",
                3 => "completed",
                4 => "cancelled",
                _ => "unknown"
            };
        }

        public static bool CanCancel(Order order)
        {
            return order.Status == 0
                && order.PaymentStatus == 0
                && order.DepositAmount == 0;
        }
    }
}
