namespace CommerceShop.Application.DTOs.OverView
{
    public class OverViewDto
    {
        public decimal TotalSales { get; set; } // order (Order Stat != 1 or 5)
        public decimal TotalCOGS { get; set; } // Product
        public int TotalCustomer { get; set; } // Application User
        public int TotalOrder { get; set; }
        public int LowStock { get; set; } // Product
    }
}
