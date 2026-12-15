namespace CommerceShop.Application.Interfaces.Ordere
{
    public interface IOrdereService
    {
        Task<CartItemDto> GetProductFree(
            int productId,
            int giftQuantity,
            CancellationToken cancellation = default);
        // عرض تفاصيل كل منتج بالكمية العميل عايزها و الصور من غير ما العميل يعمل تسجيل دخول
        Task<List<CartItemDto>> CartOrder(List<ShoppingCartDto> dto);

        // تحديد بيانات العميل و اختيار طريق الدفع و تحديد الشحن
        Task<CartDto> CheckOut(CheckOutDto dto);

        // حساب المنجات و الخصومات و الشحن و الاجمالي و حقظ الطلب و تفاصيلة و تحديث المخزون
        Task<AuthResult<ConfirmOrderDto>> ConfirmCheckOut(CheckOutDto dto);
    }
}
