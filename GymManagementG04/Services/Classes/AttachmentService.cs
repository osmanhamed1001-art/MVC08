using GymManagementG04.Services.Interface;

namespace GymManagementG04.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {

        private readonly IWebHostEnvironment _webHostEnvironment;
        public AttachmentService(IWebHostEnvironment webHostEnvironment)
        {
            this._webHostEnvironment = webHostEnvironment;
        }

        private static readonly string[] AllowedExtensions = [ ".png", ".jpg", ".jpeg" ];

        public async Task<string?> UpLoadAsync(Stream filestream, string fileName, string folderName, CancellationToken ct = default)
        {
            if (filestream is null || !filestream.CanRead) return null;
            if (filestream.Length == 0) return null;
            if (filestream.Length > 5 * 1024 * 1024) return null;

            var extensions = Path.GetExtension(fileName);
            if (string.IsNullOrEmpty(extensions) || !AllowedExtensions.Contains(extensions.ToLowerInvariant())) return null;


            var UpLofolderPath = GetfolderPath(folderName);
            Directory.CreateDirectory(UpLofolderPath);
            var storedFileName = $"{Guid.NewGuid()}{extensions}";
            var filefullPath = Path.Combine(UpLofolderPath, storedFileName);
            try
            {

                using var fs = new FileStream(filefullPath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                await filestream.CopyToAsync(fs, ct);
                return storedFileName;

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }
        public bool Delete(string fileName, string folderName)
        {
           if(string.IsNullOrEmpty(fileName)||string.IsNullOrEmpty(folderName)) return false;

            try
            {
                var fullpath = Path.Combine(GetfolderPath(folderName), Path.GetFileName(fileName));

                if (!Path.Exists(fullpath)) return false;

                File.Delete(fullpath);
                return false;
            }
            catch (Exception ex) 
            {
                Console.WriteLine(ex.Message);
                return false;

            }

         
        }
        public (Stream Stream, string contentType)? GetFile(string fileName, string folderName)
        {
            if (string.IsNullOrEmpty(fileName) || string.IsNullOrEmpty(folderName)) return null;

             var fullpath = Path.Combine(GetfolderPath(folderName), Path.GetFileName(fileName));

                if (!Path.Exists(fullpath)) return null;

            var contentType = Path.GetExtension(fullpath).ToLowerInvariant() switch
            {
                ".jpg"or"jpeg"=>"image/jpeg",
                ".png"=>"image/png",
                _ =>"application/octet-stream"
            };
            var stream = new FileStream(fullpath, FileMode.Open, FileAccess.Read, FileShare.None);
            return (stream, contentType);

        }


        



        private string GetfolderPath(string folderName)
        {
            return Path.Combine(_webHostEnvironment.ContentRootPath, folderName);
        }

    }
}
