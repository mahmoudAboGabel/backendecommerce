namespace CommerceShop.Models.Discount
{
    public class DiscountRule
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int DiscountRuleId { get; set; }

        [Required]
        public int DiscountId { get; set; }

        [Required]
        public int BuyProductId { get; set; }

        public int? GiftProductId { get; set; }

        [Required]
        public int BuyQuantity { get; set; } = 1;

        [Required]
        public int GiftQuantity { get; set; } = 0;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal DiscountValue { get; set; } = 0;

        public string Description { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;

        [ForeignKey(nameof(DiscountId))]
        public virtual Discounts? Discount { get; set; }

        [ForeignKey(nameof(BuyProductId))]
        [InverseProperty(nameof(Product.Product.BuyProductRules))]
        public virtual Product.Product? BuyProduct { get; set; }

        [ForeignKey(nameof(GiftProductId))]
        [InverseProperty(nameof(Product.Product.GiftProductRules))]
        public virtual Product.Product? GiftProduct { get; set; }
    }
}