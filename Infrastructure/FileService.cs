namespace CommerceShop.Infrastructure
{
    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _env;
        private readonly ILogger<FileService> _logger;


        public FileService(IWebHostEnvironment env, ILogger<FileService> logger)
        {
            _env = env;
            _logger = logger;
        }
        // Save Images
        public async Task<List<string>> SaveImagesAsync(List<IFormFile>? files,string folder)
        {
            var result = new List<string>();

            if (files == null || !files.Any())
                return result;

            // wwwroot/uploads/{folder}/images
            var path = Path.Combine(
                _env.WebRootPath,
                "uploads",
                folder,
                "images"
            );

            // لو الفولدر مش موجود يتم إنشاؤه
            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);

            foreach (var file in files)
            {
                // إنشاء اسم فريد للصورة
                var name = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

                // المسار الكامل للصورة
                var fullPath = Path.Combine(path, name);

                // حفظ الصورة
                using var stream = new FileStream(
                    fullPath,
                    FileMode.Create
                );
                // save image from device client in the server side
                await file.CopyToAsync(stream);

                // الرابط الذي سيتم تخزينه في Database
                result.Add($"/uploads/{folder}/images/{name}");
            }
            // return full path image to database table
            return result;
        }

        public async Task<string> SaveImagesAsync(IFormFile? file, string folder)
        {
            if (file == null)
                throw new ArgumentNullException(nameof(file));
            // save images in this folder
            var path = Path.Combine(
                _env.WebRootPath,
                "uploads",
                folder,
                "images"
            );

            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);

            var name = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

            var fullPath = Path.Combine(path, name);

            using var stream = new FileStream(
                fullPath,
                FileMode.Create
            );

            await file.CopyToAsync(stream);

            return $"/uploads/{folder}/images/{name}";
        }

        public async Task<string?> MoveRegistrationImageAsync(
           string? tempImagePath,
           string userId)
        {
            if (string.IsNullOrWhiteSpace(tempImagePath))
                return null;

            // إزالة / أو \ من بداية المسار
            tempImagePath = tempImagePath.TrimStart(
                '/',
                '\\');

            // المسار الفعلي للصورة داخل wwwroot
            string sourcePath = Path.Combine(
                _env.WebRootPath,
                tempImagePath.Replace(
                    '/',
                    Path.DirectorySeparatorChar));

            // التأكد أن الصورة موجودة
            if (!File.Exists(sourcePath))
            {
                _logger.LogWarning(
                    "Temporary registration image was not found: {Path}",
                    sourcePath);

                return null;
            }

            // امتداد الصورة الأصلي
            string extension = Path.GetExtension(sourcePath);

            // اسم الصورة النهائي
            string fileName = $"{userId}{extension}";

            // مجلد الصور النهائي
            string destinationDirectory = Path.Combine(
                _env.WebRootPath,
                "uploads",
                "Useres",
                "images");

            // إنشاء المجلد إذا لم يكن موجودًا
            Directory.CreateDirectory(destinationDirectory);

            // المسار النهائي للصورة
            string destinationPath = Path.Combine(
                destinationDirectory,
                fileName);

            // نقل الصورة
            File.Move(
                sourcePath,
                destinationPath,
                overwrite: true);

            // المسار النسبي الذي سيتم تخزينه في Database
            return $"/uploads/Useres/images/{fileName}";
        }


        public async Task<List<string>> SaveVideosAsync(
            List<IFormFile> files,
            string folderName)
        {
            var videoUrls = new List<string>();

            var folderPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                "Uploads",
                folderName,
                "Videos"
            );

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            foreach (var file in files)
            {
                if (file == null || file.Length == 0)
                    continue;

                var extension = Path.GetExtension(file.FileName);

                var allowedExtensions = new[]
                {
            ".mp4", ".webm", ".mov"
        };

                if (!allowedExtensions.Contains(
                    extension,
                    StringComparer.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException(
                        "Invalid video format."
                    );
                }

                var fileName = $"{Guid.NewGuid()}{extension}";

                var filePath = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(
                    filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                videoUrls.Add(
                    $"/Uploads/{folderName}/Videos/{fileName}"
                );
            }

            return videoUrls;
        }

        public Task DeleteFile(string fileUrl)
        {
            if (string.IsNullOrWhiteSpace(fileUrl))
                return Task.CompletedTask;

            var relativePath = fileUrl.TrimStart('/')
                .Replace('/', Path.DirectorySeparatorChar);

            var filePath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot",
                relativePath.Replace(
                    $"Uploads{Path.DirectorySeparatorChar}",
                    $"Uploads{Path.DirectorySeparatorChar}"
                )
            );

            if (File.Exists(filePath))
                File.Delete(filePath);

            return Task.CompletedTask;
        }
        public Task DeleteFile(List<string> fileUrls)
        {
            if (fileUrls == null || fileUrls.Count == 0)
                return Task.CompletedTask;

            foreach (var fileUrl in fileUrls)
            {
                if (string.IsNullOrWhiteSpace(fileUrl))
                    continue;

                var relativePath = fileUrl.TrimStart('/')
                    .Replace('/', Path.DirectorySeparatorChar);

                var filePath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "wwwroot",
                    relativePath
                );

                if (File.Exists(filePath))
                    File.Delete(filePath);
            }

            return Task.CompletedTask;
        }
    }
}
