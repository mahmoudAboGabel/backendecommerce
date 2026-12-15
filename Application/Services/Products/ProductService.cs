namespace CommerceShop.Application.Services.Products
{
    public class ProductService : IProductService
    {
        private readonly IProductsRepository _productsRepository;
        private readonly IProductReviewRepository _ProductReviewRepository;
        private readonly IProductImageRepository _ProductImageRepository;
        private readonly IProductVedioRepository _ProductVedioRepository;
        private readonly IDiscountRulesRepo _discountrulesRepo;
        private readonly IOrdereDetailsRepository _OrdereDetailsRepository;
        private readonly IFileService _fileService;
        private readonly IUnitOfWork _UnitOfWork;

        public ProductService(
            IProductsRepository productsRepository,
            IProductReviewRepository productReviewRepository,
            IProductImageRepository productImageRepository,
            IProductVedioRepository productVedioRepository,
            IDiscountRulesRepo discountRulesRepo,
            IOrdereDetailsRepository ordereDetailsRepository,
            IUnitOfWork unitOfWork,
            IFileService fileService)
        {
            _productsRepository = productsRepository;
            _ProductReviewRepository = productReviewRepository;
            _ProductImageRepository = productImageRepository;
            _ProductVedioRepository = productVedioRepository;
            _discountrulesRepo = discountRulesRepo;
            _OrdereDetailsRepository = ordereDetailsRepository;
            _UnitOfWork = unitOfWork;
            _fileService = fileService;
        }
        public Task<PagedResult<ProductDto>> GetProductAll(PaginationQuery page)
            => _productsRepository.GetProductsAllAsync(page);
        public Task<PagedResult<ProductDto>> GetActiveProductAll(PaginationQuery page)
            => _productsRepository.GetActiveProductsAllAsync(page);
        public async Task<ProductDto?> GetProdcutById(int Id, CancellationToken cancellation = default)
        {
            // 1-Get product
            ProductDto? dto = await _productsRepository.GetProdcutById(Id, cancellation);
            if (dto == null)
                throw new NotFoundException("Prodcut Not Found");
            return dto;
        }
        public async Task<ProductDto?> GetProdcutforUserBySlug(string slug, CancellationToken cancellation = default)
        {
            // 1-Get product
            ProductDto? dto = await _productsRepository.GetProdcutforUserById(slug, cancellation);
            if (dto == null)
                throw new NotFoundException("Prodcut Not Found");
            return dto;
        }
        
        // update state product (Active - NotActive)
        public async Task StateProduct(int productId,bool Active)
        {
            // 1-Get product
            Product? item = await _productsRepository.GetByIdAsync(productId);
            if(item == null)
            {
                throw new NotFoundException("Prodcut Not Found");
            }
            item.IsActive = Active;
            _productsRepository.Update(item);
            await _UnitOfWork.SaveChangesAsync();
        }
        public async Task AddProductAsync(Add_UpdateProductDto dto)
        {
            // 1. Create Product
            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                StockQuantity = dto.StockQuantity,
                PurchasePrice = dto.PurchasePrice,
                SizeId = dto.SizeId,
                ColorId = dto.ColorId,
                BrandId = dto.BrandId,
                CategoryId = dto.CategoryId,
                SubCategoryId = dto.SubCategoryId,
                Slug = dto.Slug,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            // التأكد ان ال slug مش متكرر
            var item = await _productsRepository.Unique(product.Slug);
            if(item != null)
                throw new WrongException($"Slug Is Already Exist , Product {item.Name}");
            // 2. Save Images (Optional)
            if (dto.ImageFiles != null && dto.ImageFiles.Any())
            {
                var imageUrls = await _fileService.SaveImagesAsync(
                    dto.ImageFiles,
                    "Product"
                );

                bool isMain = true;

                foreach (var imageUrl in imageUrls)
                {
                    product.Images.Add(new ProductImage
                    {
                        ImageUrl = imageUrl,
                        IsMain = isMain
                    });

                    isMain = false;
                }
            }

            // 3. Save Videos (Optional)
            if (dto.VideoFiles != null && dto.VideoFiles.Any())
            {
                var videoUrls = await _fileService.SaveVideosAsync(
                    dto.VideoFiles,
                    "Product"
                );

                bool isMain = true;

                foreach (var videoUrl in videoUrls)
                {
                    product.Vedios.Add(new ProductVideo
                    {
                        VideoUrl = videoUrl,
                        IsMain = isMain
                    });

                    isMain = false;
                }
            }

            // 4. Save Product + Images + Videos
            await _productsRepository.AddAsync(product);

            await _UnitOfWork.SaveChangesAsync();
        }
        public async Task UpdateProductAsync(
            int ProductId, 
            Add_UpdateProductDto dto,
            CancellationToken cancellation = default)
        {
            // 1. Get Product with Images and Videos
            var product = await _productsRepository.ProductwithImagesandVideos(ProductId, cancellation);

            if (product == null)
                throw new NotFoundException("Product not found.");
            // Exist slug
            var item = await _productsRepository.Unique(dto.Slug);
            // يتم فحص اذا كان ال slug موجود في اي منتج في الجدول ولا لاء عدا المنتج نفسو
            if(item != null)
            {
                if (item.Id != ProductId)
                    throw new WrongException($"Slug Is Already Exist , Product {item.Name}");
            }

            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.StockQuantity = dto.StockQuantity;
            product.PurchasePrice = dto.PurchasePrice;
            product.Slug = dto.Slug;
            product.SizeId = dto.SizeId;
            product.ColorId = dto.ColorId;
            product.BrandId = dto.BrandId;
            product.CategoryId = dto.CategoryId;
            product.SubCategoryId = dto.SubCategoryId;
            product.CategoryId = dto.CategoryId;

            _productsRepository.Update(product);
            await _UnitOfWork.SaveChangesAsync(cancellation);
        }
        public async Task UpdateProductMediaAsync(UpdateProductMediaDto dto, CancellationToken cancellation = default)
        {
            // 1. Get Product with Images and Videos
            var product = await _productsRepository.ProductwithImagesandVideos(dto.ProductId, cancellation);
            if (product == null)
                throw new NotFoundException("Product not found.");

            var deletedFileUrls = new List<string>();

            // 2. Delete Selected Images
            if (dto.ImageIdsToDelete != null &&
                dto.ImageIdsToDelete.Any())
            {
                var imagesToDelete = product.Images
                    .Where(i => dto.ImageIdsToDelete.Contains(i.ImageUrl))
                    .ToList();

                foreach (var image in imagesToDelete)
                {
                    deletedFileUrls.Add(image.ImageUrl);
                    product.Images.Remove(image);
                }
            }

            // 3. Delete Selected Videos
            if (dto.VideoIdsToDelete != null &&
                dto.VideoIdsToDelete.Any())
            {
                var videosToDelete = product.Vedios
                    .Where(v => dto.VideoIdsToDelete.Contains(v.VideoUrl))
                    .ToList();

                foreach (var video in videosToDelete)
                {
                    deletedFileUrls.Add(video.VideoUrl);
                    product.Vedios.Remove(video);
                }
            }

            // 4. Add New Images
            if (dto.ImageFiles != null && dto.ImageFiles.Any())
            {
                var imageUrls = await _fileService.SaveImagesAsync(
                    dto.ImageFiles, "Product"
                );

                foreach (var url in imageUrls)
                {
                    product.Images.Add(new ProductImage
                    {
                        ImageUrl = url,
                        IsMain = false
                    });
                }
            }

            // 5. Add New Videos
            if (dto.VideoFiles != null && dto.VideoFiles.Any())
            {
                var videoUrls = await _fileService.SaveVideosAsync(
                    dto.VideoFiles, "Product"
                );

                foreach (var url in videoUrls)
                {
                    product.Vedios.Add(new ProductVideo
                    {
                        VideoUrl = url,
                        IsMain = false
                    });
                }
            }

            // 6. Set Main Image
            if (dto.MainImageId != null)
            {
                var mainImage = product.Images.FirstOrDefault(
                    i => i.ImageUrl == dto.MainImageId
                );

                if (mainImage == null)
                    throw new NotFoundException("Main image not found.");

                foreach (var image in product.Images)
                    image.IsMain = image.Id == mainImage.Id;
            }
            else if (!product.Images.Any(i => i.IsMain))
            {
                var firstImage = product.Images.FirstOrDefault();

                if (firstImage != null)
                    firstImage.IsMain = true;
            }

            // 7. Set Main Video
            if (dto.MainVideoId != null)
            {
                var mainVideo = product.Vedios.FirstOrDefault(
                    v => v.VideoUrl == dto.MainVideoId
                );

                if (mainVideo == null)
                    throw new Exception("Main video not found.");

                foreach (var video in product.Vedios)
                    video.IsMain = video.Id == mainVideo.Id;
            }
            else if (!product.Vedios.Any(v => v.IsMain))
            {
                var firstVideo = product.Vedios.FirstOrDefault();

                if (firstVideo != null)
                    firstVideo.IsMain = true;
            }

            // 8. Save Database Changes
            await _UnitOfWork.SaveChangesAsync();

            // 9. Delete Physical Files After Database Save
            foreach (var url in deletedFileUrls)
            {
                await _fileService.DeleteFile(url);
            }
        }

        public async Task Delete(int productId, CancellationToken cancellationToken = default)
        {
            // 1. Get Product
            Product? product =
                await _productsRepository.GetByIdAsync(productId, cancellationToken);

            if (product == null)
                throw new NotFoundException("Product not found");

            // 2. Check Discount Rules
            bool exist = await _discountrulesRepo.ExistsAsync(
                d => d.GiftProductId == product.Id ||
                     d.BuyProductId == product.Id,
                cancellationToken);

            if (exist)
                throw new WrongException(
                    $"This {product.Name} Is Connected To Discounts");

            // 3. Check Product Reviews
            exist = await _ProductReviewRepository.ExistsAsync(
                p => p.ProductId == product.Id,
                cancellationToken);

            if (exist)
                throw new WrongException(
                    $"This {product.Name} Is Connected To Product Reviews");

            // 4. Check Product Orders
            exist = await _OrdereDetailsRepository.ExistsAsync(
                p => p.ProductId == product.Id,
                cancellationToken);

            if (exist)
                throw new WrongException(
                    $"This {product.Name} Is Connected To Product Orders");

            // 5. Get Product Media
            var images = await Pagination.ReadAllPagesAsync(
                (page, size, ct) => _ProductImageRepository.FindAsync(
                    page,
                    size,
                    p => p.ProductId == productId,
                    ct),
                cancellationToken);

            var videos = await Pagination.ReadAllPagesAsync(
                (page, size, ct) => _ProductVedioRepository.FindAsync(
                    page,
                    size,
                    p => p.ProductId == productId,
                    ct),
                cancellationToken);

            // 6. Get Media URLs
            var mediaUrls = images
                .Select(p => p.ImageUrl)
                .Concat(videos.Select(p => p.VideoUrl))
                .Where(url => !string.IsNullOrWhiteSpace(url))
                .ToList();

            // 7. Delete Media Records
            _ProductImageRepository.Delete(images);
            _ProductVedioRepository.Delete(videos);

            // 8. Delete Product
            _productsRepository.Delete(product);

            // 9. Save Database Changes
            await _UnitOfWork.SaveChangesAsync(cancellationToken);

            // 10. Delete Physical Files
            await _fileService.DeleteFile(mediaUrls);
        }
    }
}