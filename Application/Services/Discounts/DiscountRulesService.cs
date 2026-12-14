namespace CommerceShop.Application.Services.Discounts
{
    public class DiscountRulesService : IDiscountRulesService
    {
        private readonly IDiscountRepo _discountsRepo;
        private readonly IDiscountRulesRepo _discountsRulesRepo;
        private readonly IProductsRepository _productsRepository;
        private readonly IUnitOfWork _unitOfWork;
        public DiscountRulesService(
            IDiscountRepo discountRepo,
            IDiscountRulesRepo discountRulesRepo,
            IProductsRepository productsRepository,
            IUnitOfWork unitOfWork
            )
        {
            _discountsRepo = discountRepo;
            _discountsRulesRepo = discountRulesRepo;
            _productsRepository = productsRepository;
            _unitOfWork = unitOfWork;
        }
        public async Task<PagedResult<DiscountRuleDto>> GetAllAsync(
            int pageNumber = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            pageNumber = Pagination.NormalizePageNumber(pageNumber);
            pageSize = Pagination.NormalizePageSize(pageSize);

            // return discount rules
            var items = await _discountsRulesRepo.GetAllAsync(pageNumber, pageSize, cancellationToken);

            var result = new List<DiscountRuleDto>();

            foreach (var item in items.Items ?? [])
            {
                // return productdto
                var BuyProduct = await _productsRepository.GetByExpretionAsync(
                    p => p.Id == item.BuyProductId,
                    cancellationToken,
                    p => p.Images);

                int productId = 0;

                Product? GiftProduct = null;
                if (item.GiftProductId.HasValue)
                {
                    GiftProduct = await _productsRepository
                        .GetByExpretionAsync(
                            p => p.Id == item.GiftProductId.Value,
                            cancellationToken,
                            p => p.Images);
                    if (GiftProduct == null)
                        throw new NotFoundException("Product Not Found!");
                    productId = GiftProduct.Id;
                }

                result.Add(new DiscountRuleDto
                {
                    Id = item.DiscountRuleId,
                    DiscountId = item.DiscountId,

                    BuyProductId = item.BuyProductId,
                    BuyProductName = BuyProduct?.Name,
                    BuyProductImage = BuyProduct?.Images.Where(m => m.IsMain).Select(m => m.ImageUrl).FirstOrDefault(),

                    GiftProductId = productId,
                    GiftProductName = GiftProduct?.Name,
                    GiftProductImage = GiftProduct?.Images.Where(m => m.IsMain).Select(m => m.ImageUrl).FirstOrDefault(),

                    BuyQuantity = item.BuyQuantity,
                    GiftQuantity = item.GiftQuantity,
                    DiscountValue = item.DiscountValue,
                    Description = item.Description,
                    IsActive = item.IsActive
                });
            }
            return new PagedResult<DiscountRuleDto>
            {
                Items = result,
                PageNumber = items.PageNumber,
                PageSize = items.PageSize,
                TotalCount = items.TotalCount,
                TotalPages = items.TotalPages
            };
        }

        public async Task AddDiscount(DiscountRuleDto dto, CancellationToken cancellationToken = default)
        {
            // 1. Check Discount
            var discount = await _discountsRepo.GetByIdAsync(dto.DiscountId, cancellationToken);

            if (discount is null)
                throw new NotFoundException("Discount was not found.");

            // 2. Check Buy Product
            var buyProduct = await _productsRepository
                .GetByIdAsync(dto.BuyProductId, cancellationToken);

            if (buyProduct is null)
                throw new NotFoundException("Buy product was not found.");

            // 3. Validate Buy Quantity
            if (dto.BuyQuantity <= 0)
                throw new WrongException("Buy quantity must be greater than zero.");

            // 4. Check if product already has another discount
            if (buyProduct.DiscountId.HasValue)
                throw new WrongException("This product is already assigned to a discount.");

            // 5. BOGO Discount
            if (discount.DiscountTypeId == 14)
            {
                dto.DiscountValue = 0;

                if (dto.GiftProductId <= 0)
                {
                    throw new WrongException("Please select a gift product for this offer.");
                }

                if (dto.GiftQuantity <= 0)
                    throw new WrongException("Gift quantity must be greater than zero.");

                if (dto.GiftProductId == dto.BuyProductId)
                    throw new WrongException("Buy product and gift product must be different.");

                // Check Gift Product
                var giftProduct = await _productsRepository
                    .GetByIdAsync(dto.GiftProductId, cancellationToken);

                if (giftProduct is null)
                    throw new NotFoundException("Gift product was not found.");

                // Check Gift Stock
                if (giftProduct.StockQuantity < dto.GiftQuantity)
                    throw new InvalidquantityProduct("Insufficient stock for the selected gift product.");
            }
            else
            {
                // 6. Regular Discount
                if (dto.DiscountValue <= 0)
                    throw new WrongException("Discount value must be greater than zero.");

                dto.GiftProductId = 0;
                dto.GiftQuantity = 0;
            }

            // 7. Check Buy Product Stock
            if (buyProduct.StockQuantity < dto.BuyQuantity)
                throw new InvalidquantityProduct(
                    "Insufficient stock for the selected buy product.");

            // 8. Create Discount Rule
            var rule = new DiscountRule
            {
                DiscountId = dto.DiscountId,
                BuyProductId = dto.BuyProductId,
                GiftProductId = dto.GiftProductId == 0 ? null : dto.GiftProductId,
                BuyQuantity = dto.BuyQuantity,
                GiftQuantity = dto.GiftQuantity,
                DiscountValue = dto.DiscountValue,
                Description = dto.Description,
                IsActive = dto.IsActive
            };

            await _discountsRulesRepo.AddAsync(rule, cancellationToken);

            // 9. Assign Discount To Buy Product
            buyProduct.DiscountId = dto.DiscountId;

            _productsRepository.Update(buyProduct);

            // 10. Save Changes
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }


        public async Task UpdateAddDiscount(int id, DiscountRuleDto dto, CancellationToken cancellationToken = default)
        {
            // 1. Get existing discount rule
            var rule = await _discountsRulesRepo.GetByIdAsync(id, cancellationToken);

            if (rule is null)
                throw new NotFoundException("Discount rule was not found.");

            // 2. Validate discount
            var discount = await _discountsRepo.GetByIdAsync(dto.DiscountId, cancellationToken);

            if (discount is null)
                throw new NotFoundException("Discount was not found.");

            // 3. Get old and new buy products
            var oldProduct = await _productsRepository
                .GetByIdAsync(rule.BuyProductId, cancellationToken);

            if (oldProduct is null)
                throw new NotFoundException("The previously assigned buy product was not found.");

            var newProduct = await _productsRepository
                .GetByIdAsync(dto.BuyProductId, cancellationToken);

            if (newProduct is null)
                throw new NotFoundException("Buy product was not found.");

            // 4. Validate quantities
            if (dto.BuyQuantity <= 0)
                throw new InvalidquantityProduct(
                    "Buy quantity must be greater than zero.");

            if (dto.GiftQuantity < 0)
                throw new InvalidquantityProduct(
                    "Gift quantity cannot be negative.");

            // 5. BOGO validation
            if (discount.DiscountTypeId == 14)
            {
                if (dto.GiftProductId <= 0)
                {
                    throw new WrongException(
                        "Please select a valid gift product for this offer.");
                }

                if (dto.GiftQuantity <= 0)
                    throw new WrongException(
                        "Gift quantity must be greater than zero.");

                dto.DiscountValue = 0;

                // Get gift product
                var giftProduct = await _productsRepository
                    .GetByIdAsync(dto.GiftProductId, cancellationToken);

                if (giftProduct is null)
                    throw new NotFoundException("Gift product was not found.");

                // Check gift stock
                if (giftProduct.StockQuantity < dto.GiftQuantity)
                    throw new InvalidquantityProduct("Insufficient stock for the selected gift product.");
            }
            else
            {
                // 6. Regular discount validation
                if (dto.DiscountValue <= 0)
                    throw new WrongException(
                        "Discount value must be greater than zero.");

                // Remove gift information for regular discounts
                dto.GiftProductId = 0;
                dto.GiftQuantity = 0;
            }

            // 7. Check buy product stock
            if (newProduct.StockQuantity < dto.BuyQuantity)
                throw new InvalidquantityProduct(
                    "Insufficient stock for the selected buy product.");

            // 8. Check if new product already has another discount
            if (newProduct.Id != oldProduct.Id &&
                newProduct.DiscountId.HasValue &&
                newProduct.DiscountId != rule.DiscountId)
            {
                throw new WrongException(
                    "The selected buy product is already assigned to another discount.");
            }

            // 9. Remove old product discount relationship
            if (oldProduct.Id != newProduct.Id &&
                oldProduct.DiscountId == rule.DiscountId)
            {
                oldProduct.DiscountId = null;
                _productsRepository.Update(oldProduct);
            }

            // 10. Assign discount to new product
            newProduct.DiscountId = dto.DiscountId;
            _productsRepository.Update(newProduct);

            // 11. Update discount rule
            rule.DiscountId = dto.DiscountId;
            rule.BuyProductId = dto.BuyProductId;
            rule.GiftProductId = dto.GiftProductId == 0 ? null : dto.GiftProductId;
            rule.BuyQuantity = dto.BuyQuantity;
            rule.GiftQuantity = dto.GiftQuantity;
            rule.DiscountValue = dto.DiscountValue;
            rule.Description = dto.Description;
            rule.IsActive = dto.IsActive;

            _discountsRulesRepo.Update(rule);

            // 12. Save all changes
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteDiscount(int Id, CancellationToken cancellationToken = default)
        {
            var rule = await _discountsRulesRepo.GetByIdAsync(Id, cancellationToken);

            if (rule is null)
                throw new NotFoundException("Discount Rule Is Not Found");

            _discountsRulesRepo.Delete(rule);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
