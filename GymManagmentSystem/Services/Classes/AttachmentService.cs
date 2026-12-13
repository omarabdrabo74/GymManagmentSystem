using MVC06.Services.Interfaces;

namespace MVC06.Services.Classes
{
    public class AttachmentService : IAttachmentService
    {
        private const long MaxSize = 5 * 1024 * 2014;
        private static readonly string[] AllowedExtensions = [".png", ".jpg", ".jpeg"];
        private readonly IWebHostEnvironment _env;

        public AttachmentService(IWebHostEnvironment env)
        {
            _env = env;
        }

      

        public async Task<string?> UploadAsync(Stream filestream, string filename, string foldername, CancellationToken ct = default)
        {
            //1-check file
            if (filestream == null) return null;
            if (filestream.Length == 0) return null;
            if (filestream.Length > MaxSize && !filestream.CanRead) return null;
          var extension=  Path.GetExtension(filename);
            if (string.IsNullOrEmpty(extension) || !AllowedExtensions.Contains(extension.ToLowerInvariant())) 
            {
                return null;
            }
            //2-locate folder
         var uploadsFolderPath=   GetFolderPath(foldername);
            Directory.CreateDirectory(uploadsFolderPath);
            //3-make file naem unique
            var storedfilename = $"{Guid.NewGuid()}{extension}";
            //4-create full path
            var filefullpath= Path.Combine(uploadsFolderPath, storedfilename);
            try
            {
                using var fs = new FileStream(filefullpath, FileMode.CreateNew, FileAccess.Write, FileShare.None);
                await filestream.CopyToAsync(fs, ct);
                return storedfilename;
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return null;

            }
        }
        public bool Delete(string filename, string FolderName)
        {
            if (string.IsNullOrEmpty(filename) || string.IsNullOrEmpty(FolderName)) return false;
            try
            {
                var fullpath = Path.Combine(GetFolderPath(FolderName), Path.GetFileName(filename));
                if (!File.Exists(fullpath)) return false;
                File.Delete(fullpath);
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }
        public (Stream stream, string ContentType)? GetFile(string filename, string foldername)
        {
            if (string.IsNullOrEmpty(filename) || string.IsNullOrEmpty(foldername)) return null;
            var fullpath=Path.Combine(GetFolderPath(foldername), Path.GetFileName(filename));
            if (!File.Exists(fullpath)) return null;
            var contenttype = Path.GetExtension(fullpath).ToLowerInvariant() switch
            {
                ".jpg" or ".jpeg" => "image/jpeg",
                ".png" => "image/png",
                _ => "application/octet-stream"
            };
            var stream = new FileStream(fullpath, FileMode.Open, FileAccess.Read, FileShare.Read);
            return (stream, contenttype);
        }
        private string GetFolderPath(string foldername)
        {
            return Path.Combine(_env.ContentRootPath,foldername);
        }

        
    }
}
