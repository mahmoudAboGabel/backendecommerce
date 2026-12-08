namespace CommerceShop.Application.DTOs.Payments
{
    // ده الكلاس الرئيسي اللي هيستقبل البيانات القادمة من Paymob.
    public class PaymobWebhookDto
    {
        [JsonPropertyName("obj")]
        public PaymobWebhookObject? Obj { get; set; }
    }
    // الكلاس ده بيمثل البيانات الموجودة داخل obj.
    public class PaymobWebhookObject
    {
        [JsonPropertyName("success")]
        public bool Success { get; set; }

        [JsonPropertyName("order")]
        public PaymobWebhookOrder? Order { get; set; }
    }
    // الكلاس ده مسؤول عن استخراج رقم الطلب الخاص بموقعك من البيانات اللي Paymob بعتها.
    public class PaymobWebhookOrder
    {
        [JsonPropertyName("merchant_order_id")]
        public int? MerchantOrderId { get; set; }
    }
}
