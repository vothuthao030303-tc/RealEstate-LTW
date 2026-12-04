namespace RealEstate.Helpers
{
    public static class PropertyStatusHelper
    {
        public static bool IsValid(byte status)
        {
            return status is 0 or 1 or 2 or 3;
        }

        public static string GetName(byte status)
        {
            return status switch
            {
                0 => "Ngừng hoạt động",
                1 => "Đang bán",
                2 => "Đã đặt cọc",
                3 => "Đã bán",
                _ => "Không xác định"
            };
        }

        public static string GetCssClass(byte status)
        {
            return status switch
            {
                0 => "hv-property-status-inactive",
                1 => "hv-property-status-active",
                2 => "hv-property-status-warning",
                3 => "hv-property-status-danger",
                _ => "hv-property-status-inactive"
            };
        }
        public static byte[] GetAllowedTransitions(byte status)
        {
            return status switch
            {
                0 => new byte[] { 1 },
                1 => new byte[] { 0, 2, 3 },
                2 => new byte[] { 1, 3 },
                _ => Array.Empty<byte>()
            };
        }

        public static bool CanTransition(byte current, byte next)
        {
            return GetAllowedTransitions(current).Contains(next);
        }
    }
}