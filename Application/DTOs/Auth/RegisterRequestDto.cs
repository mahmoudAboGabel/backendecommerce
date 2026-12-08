namespace CommerceShop.Application.DTOs.Auth
{
    /// <summary>Request body for POST /api/admin/auth/register</summary>
    public sealed record RegisterRequestDto
    {
        [Required(ErrorMessage = "الاسم بالكامل مطلوب.")]
        [MaxLength(100, ErrorMessage = "يجب ألا يتجاوز الاسم بالكامل 100 حرف.")]
        public string FullName { get; init; } = string.Empty;

        [Required(ErrorMessage = "البريد الإلكتروني مطلوب.")]
        [EmailAddress(ErrorMessage = "صيغة البريد الإلكتروني غير صحيحة.")]
        [MaxLength(150, ErrorMessage = "يجب ألا يتجاوز البريد الإلكتروني 150 حرفاً.")]
        public string Email { get; init; } = string.Empty;

        [Required(ErrorMessage = "كلمة المرور مطلوبة.")]
        [MinLength(8, ErrorMessage = "يجب ألا تقل كلمة المرور عن 8 أحرف.")]
        [MaxLength(100, ErrorMessage = "يجب ألا تتجاوز كلمة المرور 100 حرف.")]
        public string Password { get; init; } = string.Empty;

        [Required(ErrorMessage = "رقم الهاتف مطلوب.")]
        [MinLength(8, ErrorMessage = "يجب ألا يقل رقم الهاتف عن 8 أرقام.")]
        [MaxLength(100, ErrorMessage = "يجب ألا يتجاوز رقم الهاتف 100 رقم.")]
        public string PhoneNumber { get; init; } = string.Empty;

        [Required(ErrorMessage = "تأكيد كلمة المرور مطلوب.")]
        [Compare(nameof(Password), ErrorMessage = "كلمة المرور وتأكيد كلمة المرور غير متطابقين.")]
        [MinLength(8, ErrorMessage = "يجب ألا يقل تأكيد كلمة المرور عن 8 أحرف.")]
        [MaxLength(100, ErrorMessage = "يجب ألا يتجاوز تأكيد كلمة المرور 100 حرف.")]
        public string ConfirmPassword { get; init; } = string.Empty;

        [Required(ErrorMessage = "المنطقة مطلوبة.")]
        [StringLength(200, ErrorMessage = "يجب ألا تتجاوز المنطقة 200 حرف.")]
        public string Area { get; set; } = string.Empty;

        [Required(ErrorMessage = "العنوان مطلوب.")]
        [StringLength(200, ErrorMessage = "يجب ألا يتجاوز العنوان 200 حرف.")]
        public string Address { get; set; } = string.Empty;

        [MaxLength(255, ErrorMessage = "مسار الصورة يجب ألا يتجاوز 255 حرفاً.")]
        public string? ProfileImage { get; init; }

        public IFormFile? FormFile { get; set; }

        public bool EmailConfirmed { get; init; } = false;

        [Required(ErrorMessage = "المدينة مطلوبة.")]
        [Range(1, int.MaxValue, ErrorMessage = "برجاء اختيار مدينة صالحة.")]
        public int CityId { get; set; }

        [Required(ErrorMessage = "نوع الحساب مطلوب.")]
        [MaxLength(50, ErrorMessage = "يجب ألا يتجاوز اسم الدور 50 حرفاً.")]
        public string RoleName { get; init; } = "Customer";
        public int RoleId { get; set; } = 2;
    }
}
