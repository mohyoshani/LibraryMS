namespace LibraryMS.Helper
{
 
    public class FileHandler : IFileHandler
    {
        private const long MaxFileSize = 20 * 1024 * 1024; 
        private readonly string[] _allowedExtensions = [ ".jpg", ".jpeg", ".png"];
        private readonly ILogger<FileHandler> _logger;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public FileHandler(ILogger<FileHandler> logger, IWebHostEnvironment webHostEnvironment)
        {
            _logger = logger;
            _webHostEnvironment = webHostEnvironment;
        }
        public async Task<string> CreateFileAsync(IFormFile file)
        {

            if(file == null || file.Length == 0)
            {
                _logger.LogError("File is empty or null");
                throw new ArgumentException("File is empty or null");
            }

            if (file.Length > MaxFileSize)
            {
                _logger.LogError("File size exceeds the allowed limit (20MB).");
                throw new ArgumentException("File size exceeds the allowed limit (20MB).");
            }

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!_allowedExtensions.Contains(extension))
            {
                _logger.LogError("Unsupported file type attempted to be uploaded.");
                throw new ArgumentException("Unsupported file type attempted to be uploaded.");
            }

       

            var fileName = $"{Guid.NewGuid()}{extension}";

            //filePath
            // allow me to store the images in the wwwroot/images folder and ensure the location of wwwroot
            var folderPath = Path.Combine(_webHostEnvironment.WebRootPath, "images"); 
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }
            
            var filePath = Path.Combine(folderPath, fileName);
            using (var stream = File.Create(filePath))
            {
                await file.CopyToAsync(stream);
            }
            return "/images/" + fileName;

        }

        //public async Task<bool> DeleteOldFile(string oldFileName)
        //{

        //    var filePath = await GetOldFilePath(oldFileName);
        //    if (File.Exists(filePath))
        //    {
        //        File.Delete(filePath);
        //        return true;
        //    }
        //    return false;
        //}

        //public async Task<string> GetOldFilePath(string oldFileName)
        //{
        //    // allow me to store the images in the wwwroot/images folder and ensure the location of wwwroot
        //    var filePath = Path.Combine(_webHostEnvironment.WebRootPath, "images", oldFileName);
        //    return filePath;
        //}
    }
}
