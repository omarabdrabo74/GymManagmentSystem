namespace MVC06.Services.Interfaces
{
    public interface IAttachmentService
    {
        Task<string?> UploadAsync(Stream filestream, string filename, string foldername, CancellationToken ct = default);
      bool Delete(string filename,string FolderName);
      (Stream stream,string ContentType)?  GetFile(string filename, string foldername);
    }
}
