namespace CommerceShop.Application.Services.Ordere
{
    public class OrdereService : IOrdereService
    {
        private readonly IProductsRepository _productsRepository;
        private readonly IDiscountRepo _discountRepository;
        private readonly IDiscountRulesRepo _discountrulesRepository;
        private readonly IUserRepository _userRepo;
        private readonly ICitieRepo _CitieRepo;
        private readonly ICouponRepo _CouponRepo;
        private readonly IUserCouponsRepository _UserCouponsRepository;
        private readonly IOrdereRepository _OrdereRepository;
        private readonly IOrderStatsRepository _OrderStatsRepository;
        private readonly IOrdereDetailsRepository _OrdereDetailsRepository;
        private readonly IorderstatushistoryRepository _orderstatushistoryRepository;
        private readonly IPaymentMethodRepository _PaymentMethodRepository;
        private readonly IUnitOfWork _UnitOfWork;
        public OrdereService(
            IProductsRepository productsRepository,

            IDiscountRepo discountRepo,
            IDiscountRulesRepo discountrulesRepo,
            IUserRepository userRepository,
            ICitieRepo citieRepo,
            ICouponRepo couponRepo,
            IUserCouponsRepository userCouponsRepository,
            IOrdereRepository ordereRepository,
            IOrderStatsRepository orderStatsRepository,
            IOrdereDetailsRepository ordereDetailsRepository,
            IorderstatushistoryRepository orderstatushistoryRepository,
            IPaymentMethodRepository paymentMethodRepository,
            IUnitOfWork unitOfWork)
        {
            _productsRepository = productsRepository;

            _discountRepository = discountRepo;
            _discountrulesRepository = discountrulesRepo;
            _userRepo = userRepository;
            _CitieRepo = citieRepo;
            _CouponRepo = couponRepo;
            _UserCouponsRepository = userCouponsRepository;
            _OrdereRepository = ordereRepository;
            _OrderStatsRepository = orderStatsRepository;
            _OrdereDetailsRepository = ordereDetailsRepository;
            _orderstatushistoryRepository = orderstatushistoryRepository;
            _PaymentMethodRepository = paymentMethodRepository;

            _UnitOfWork = unitOfWork;
        }
        public async Task<CartItemDto> GetProductFree(
            int productId,
            int giftQuantity,
            CancellationToken cancellation = default)
        {
            // intilize CartItemDto
            CartItemDto cartItem = new CartItemDto();
            // 1- chek product
            var product = await _productsRepository.GetProdcutById(productId, cancellation);
            if (product == null)
                throw new NotFoundException("Product Not Found");
            cartItem.ProductId = product.Id;
            cartItem.Name = product.ProductName;
            cartItem.Price = 0;
            cartItem.Description = product.Description;
            cartItem.Quantity = giftQuantity;

            cartItem.Brand = product.BrandName;
            cartItem.Category = product.CategoryName;
            cartItem.Color = product.ColorName;
            cartItem.Size = product.SizeName;
            cartItem.SubCategory = product.SubcategoryName;

            cartItem.ImageUrl = product.ImageUrl;
            cartItem.VedioUrl = product.VedioUrl;
            cartItem.SubTotal = 0;
            return cartItem;
        }
        // Add Products and get Details
        private async Task<CartItemDto> CheckProduct(
            ShoppingCartDto dto,
            CancellationToken cancellation = default)
        {
            // intilize CartItemDto
            CartItemDto cartItem = new CartItemDto();
            // 1- chek product
            var product = await _productsRepository.GetProdcutById(dto.ProductID, cancellation);
            if (product == null)
            {
                throw new NotFoundException("Product Was Not Found");
            }

            cartItem.ProductId = product.Id;
            cartItem.Name = product.ProductName;
            cartItem.Price = product.Price;
            cartItem.Description = product.Description;
            cartItem.Quantity = dto.Quantity;

            cartItem.Brand = product.BrandName;
            cartItem.Category = product.CategoryName;
            cartItem.Color = product.ColorName;
            cartItem.Size = product.SizeName;
            cartItem.SubCategory = product.SubcategoryName;

            cartItem.ImageUrl = product.ImageUrl;
            cartItem.VedioUrl = product.VedioUrl;
            // 2- verify quantity
            if (product.StockQuantity <= dto.Quantity)
            {
                // Create History Data to store what is the happen into proudcts (soon)
                // تسجيل البيانات التي تم تحديدها ولاكن الكمية مش مكفية (فريبا
                throw new InvalidquantityProduct("Invalid quantity Product!");
            }
            // 3- Get Discount Data for product if there any discount
            var discount = await _discountRepository.
                GetByExpretionAsync(d => d.Id == product.DiscountId, cancellation, d=>d.DiscountType);
            // validate discont
            if (discount != null)
            {
                // يتم فحص اذا كان هناك قواعد خصم لهذا الخصم ام لا
                bool exist = await _discountrulesRepository.ExistsAsync(d => d.DiscountId == discount.Id);
                if(exist)
                {
                    if (discount.IsActive)
                    {
                        if (DateTime.Now >= discount.StartDate && DateTime.Now <= discount.EndDate)
                        {
                            var discountRules = await _discountrulesRepository.
                                GetByExpretionAsync(d => d.DiscountId == product.DiscountId);
                            cartItem.DiscountCode = discount.DiscountType.Code;
                            cartItem.DiscountId = discount.DiscountTypeId;
                            if (cartItem.DiscountCode == "PERCENTAGE") 
                            {
                                // خصم بنسبة مئوية (Percentage Discount)
                                cartItem.DiscountAmount = product.Price * (discountRules.DiscountValue / 100);
                                if (cartItem.DiscountAmount <= 0)
                                    throw new NotFoundException($"Error Value {discountRules.DiscountValue}");
                                cartItem.SubTotal = (product.Price - cartItem.DiscountAmount) * cartItem.Quantity;
                            }
                            else if (cartItem.DiscountCode == "FIXED_AMOUNT")
                            {
                                //خصم بقيمة ثابتة (Fixed Amount Discount)
                                cartItem.DiscountAmount = discountRules.DiscountValue;
                                if (cartItem.DiscountAmount <= 0)
                                    throw new NotFoundException($"Error Value {discountRules.DiscountValue}");
                                cartItem.SubTotal = (product.Price - cartItem.DiscountAmount) * cartItem.Quantity;
                            }
                            else if (cartItem.DiscountCode == "BOGO")
                            {
                                //اشتري واحد واحصل على الآخر (Buy One Get One)
                                if (discountRules.BuyProductId == cartItem.ProductId && discountRules.BuyQuantity == cartItem.Quantity)
                                {
                                    cartItem.GiftProductId = discountRules.GiftProductId;
                                    cartItem.GiftQuantity = discountRules.GiftQuantity;
                                    cartItem.SubTotal = (product.Price - cartItem.DiscountAmount) * cartItem.Quantity;
                                }
                                cartItem.SubTotal = product.Price * cartItem.Quantity;
                            }
                            else if (cartItem.DiscountCode == "BULK")
                            {
                                //خصم الكمية (Bulk / Quantity Discount)
                                if (discountRules.BuyProductId == cartItem.ProductId && discountRules.BuyQuantity == cartItem.Quantity)
                                {
                                    cartItem.DiscountAmount = discountRules.DiscountValue;
                                    if (cartItem.DiscountAmount <= 0)
                                        throw new NotFoundException($"Error Value {discountRules.DiscountValue}");
                                    cartItem.SubTotal = (product.Price * cartItem.Quantity) - cartItem.DiscountAmount;
                                }
                                else
                                {
                                    cartItem.SubTotal = (product.Price * cartItem.Quantity);
                                }
                            }
                        }
                        else
                        {
                            cartItem.DiscountCode = null;
                            cartItem.DiscountAmount = 0;
                            cartItem.GiftProductId = 0;
                            cartItem.GiftQuantity = 0;
                            discount.IsActive = false;
                            cartItem.SubTotal = cartItem.Price * cartItem.Quantity;
                            _discountRepository.Update(discount);
                            await _UnitOfWork.SaveChangesAsync();
                        }
                    }
                    else
                    {
                        cartItem.SubTotal = cartItem.Price * cartItem.Quantity;
                    }
                }
                else
                {
                    var editproduct = await _productsRepository.GetByIdAsync(product.Id);
                    editproduct.DiscountId = null;
                    _productsRepository.Update(editproduct);
                    await _UnitOfWork.SaveChangesAsync();
                }

            }
            else
            {
                cartItem.SubTotal = cartItem.Price * cartItem.Quantity;
            }
            return cartItem;
        }

        public async Task<List<CartItemDto>> CartOrder(List<ShoppingCartDto> dto)
        {
            List<CartItemDto> cartItemDtos = new List<CartItemDto>();
            foreach (ShoppingCartDto cartItem in dto)
            {
                cartItemDtos.Add(await CheckProduct(cartItem));
            }
            return cartItemDtos;
        }
        // تحديد بيانات العميل و اختيار طريق الدفع و تحديد الشحن
        public async Task<CartDto> CheckOut(CheckOutDto dto)
        {
            CartDto cartDto = new CartDto();
            // 1-Get User Data
            if (dto.ApplicationUserID == null)
                throw new NotFoundException("User Is Not Register!");

            var user = await _userRepo.GetByExpretionAsync(u => u.Id == dto.ApplicationUserID);

            if (user == null)
                throw new UserNotFoundException("User Is Not Found!");

            // 2-Get Shipping
            var city = await _CitieRepo.GetByIdAsync(user.CityId);
            Coupon? coupon;
            if (dto.CouponCode != null || dto.CouponCode != "")
            {
                // 2-Get coupon
                coupon = await _CouponRepo.GetByExpretionAsync(code => code.Code == dto.CouponCode);
                if(coupon != null)
                {
                    cartDto.CouponCode = dto.CouponCode;
                    cartDto.Discount = coupon.DiscountValue;
                }
            }
            else
            {
                coupon = null;
            }
            CartItemDto cartItem = new CartItemDto();
            List<CartItemDto> Items = new List<CartItemDto>();
            foreach (var data in dto.shoppingCartDto)
            {
                cartItem = await CheckProduct(data);
                cartDto.TotalAmount += cartItem.SubTotal;
                Items.Add(cartItem);
            }

            cartDto.ApplicationUserID = dto.ApplicationUserID; 
            cartDto.ShippingAmount = city.ShippingPrice;
            cartDto.Notes = dto.Notes;
            cartDto.PaymentMethod = dto.PaymentMethod;
            cartDto.TotalAmount += cartDto.ShippingAmount - cartDto.Discount;
            cartDto.Items = Items;
            return cartDto;
        }
        // حساب المنجات و الخصومات و الشحن و الاجمالي و حقظ الطلب و تفاصيلة و تحديث المخزون
        public async Task<AuthResult<ConfirmOrderDto>> ConfirmCheckOut(CheckOutDto dto)
        {
            // 1- fit items product
            //List<CartItemDto> items = new List<CartItemDto>();
            //foreach (var item in dto.shoppingCartDto)
            //{
            //    items.Add(await CheckProduct(item));
            //}

            // 2- fit main data
            CartDto cartDto = await CheckOut(dto);
            //cartDto.Items.AddRange(items);
            // 3- Get coupon data if there
            Coupon? coupon = null;
            if (cartDto.CouponCode != null)
            {
                coupon = await _CouponRepo.GetByExpretionAsync(c => c.Code == cartDto.CouponCode);
            }
            // 3- create order
            Order order = new Order();
            order.SubTotal = cartDto.TotalAmount;
            order.DiscountAmount = cartDto.Discount;
            order.TotalAmount = cartDto.TotalAmount - cartDto.Discount;
            order.ShippingCost = cartDto.ShippingAmount;
            order.Notes = cartDto.Notes;
            order.OrderStatusId = cartDto.PaymentMethod == 5 ? 6 : 1;
            order.ApplicationUserID = cartDto.ApplicationUserID;
            order.CodeId = coupon?.Id ?? null;
            order.PaymentMethodId = cartDto.PaymentMethod;
            await _UnitOfWork.BeginTransactionAsync();
            await _OrdereRepository.AddAsync(order);
            await _UnitOfWork.SaveChangesAsync();

            // 4- craete order details
            List<OrderItem> orderitems = new List<OrderItem>();
            foreach(var item in cartDto.Items)
            {
                OrderItem orderitem = new OrderItem();

                orderitem.OrderId = order.Id;
                orderitem.ProductId = item.ProductId;
                orderitem.Quantity = item.Quantity;
                orderitem.UnitPrice = item.Price;
                orderitem.DiscountAmount = item.DiscountAmount;
                orderitem.FinalPrice = item.SubTotal;
                orderitem.DiscountId = item.DiscountId;
                orderitems.Add(orderitem);
            }
            await _OrdereDetailsRepository.AddAsync(orderitems);
            await _UnitOfWork.SaveChangesAsync();

            // 5-save Order History
            OrderStatusHistory history = new OrderStatusHistory();
            history.OrderStatusId = order.OrderStatusId;
            if(order.OrderStatusId == 1)
            {
                history.Notes = "تم إنشاء الطلب بنجاح | The request has been created successfully.";
            }
            else if(order.OrderStatusId == 6)
            {
                history.Notes = "تم تأكيد الطلب وجاري تجهيزه | The order has been confirmed and is being prepared.";
            }
            history.OrderId = order.Id;
            history.ApplicationUserId = order.ApplicationUserID;
            await _orderstatushistoryRepository.AddAsync(history);
            await _UnitOfWork.SaveChangesAsync();

            // 6- save user coupon
            if(order.CodeId != null)
            {
                var usercouppon = new UserCoupon();
                usercouppon.CouponId = coupon.Id;
                usercouppon.UserId = order.ApplicationUserID;
                usercouppon.IsUsed = true;
                usercouppon.UsedDate = DateTime.UtcNow; 
                await _UserCouponsRepository.AddAsync(usercouppon);
                await _UnitOfWork.SaveChangesAsync();
            }

            var payment = await _PaymentMethodRepository.GetByIdAsync(order.PaymentMethodId);
            ConfirmOrderDto confirmOrderDto = new ConfirmOrderDto();
            confirmOrderDto.Id = order.Id;
            confirmOrderDto.OrderNumber = order.OrderNumber;
            confirmOrderDto.Amount = order.SubTotal;
            confirmOrderDto.PaymentMethod = payment.Name;
            confirmOrderDto.OrderStatus = await _OrderStatsRepository.GetOrderStatus(order.OrderStatusId);
            await _UnitOfWork.CommitTransactionAsync();
            return AuthResult<ConfirmOrderDto>.Success(confirmOrderDto);
        }
    }
}
