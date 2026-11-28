 
using GymManagment.Busniess.ResultPattern;
using Microsoft.AspNetCore.Hosting;

namespace GymManagment.Busniess.Attatchments
{
    public class AttachmentServices : IAttatchmentServices
    {
        public IWebHostEnvironment webHost { get; }

        public AttachmentServices(IWebHostEnvironment webHost)
        {
            this.webHost = webHost;
        }
       public async Task<ResultPattern<string>> UploadAsync(Stream file,string FileName,string FolderName,CancellationToken ct = default)
         {
            if (file == null || file.Length == 0)
            {
                return ResultPattern<string>.Fail("File is empty or null");
            }

            if (file.Length > AttatchmentRules.MaxFileSizeInBytes)
            {
                return ResultPattern<string>.Fail(
                    $"File size exceeds the maximum limit of {AttatchmentRules.MaxFileSizeInBytes} bytes");
            }
            //بجيب الامتداد بتاع الملف 
            var fileExtension = Path.GetExtension(FileName).ToLowerInvariant();

            if (string.IsNullOrWhiteSpace(fileExtension) ||
                !AttatchmentRules.AllowedFileExtensions.Contains(fileExtension))
            {
                return ResultPattern<string>.Fail(
                    $"File extension '{fileExtension}' is not allowed. Allowed extensions are: {string.Join(", ", AttatchmentRules.AllowedFileExtensions)}");
            }
            try
            {
                 if (!IsAllowedFolder(FolderName))
                     return ResultPattern<string>.Fail("Upload destination is not allowed.");

                 await using var input = new MemoryStream();
                 await file.CopyToAsync(input, ct);
                 input.Position = 0;

                 var header = new byte[8];
                 var headerLength = await input.ReadAsync(header.AsMemory(0, header.Length), ct);
                 var isPng = headerLength == 8
                     && header.AsSpan().SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });
                 var isJpeg = headerLength >= 3
                     && header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
                 if (!isPng && !isJpeg)
                 {
                     return ResultPattern<string>.Fail("The uploaded file is not a supported image.");
                 }

                 var folderPath = Path.Combine(webHost.ContentRootPath, FolderName);
                 Directory.CreateDirectory(folderPath);
                 var storeFileName = $"{Guid.NewGuid():N}{(isPng ? ".png" : ".jpg")}";
                 var filePath = Path.Combine(folderPath, storeFileName);
                 input.Position = 0;
                 await using var fileStream = new FileStream(
                     filePath,
                     FileMode.CreateNew,
                     FileAccess.Write,
                     FileShare.None);
                 await input.CopyToAsync(fileStream, ct);
                return ResultPattern<string>.Ok(storeFileName);
            }
             catch (OperationCanceledException) when (ct.IsCancellationRequested)
             {
                 throw;
             }
             catch (Exception)
             {
                 return ResultPattern<string>.Fail("The image could not be saved.");
            }
        }



        // (Tuple) return type to return both the stream and content type
        public (Stream stream, string contentType)? Get(string FileName, string FolderName, CancellationToken cancellationToken = default)
        {
            if (!IsSafeStoredPath(FileName, FolderName))
            {
                return null;
            }
            var filepath = Path.Combine(webHost.ContentRootPath, FolderName, FileName);
            if (!File.Exists(filepath))
            {
                return null;
            }
            //هنا انا بجيب الصوره من المسار دا 
            var fileStream = new FileStream(filepath, FileMode.Open, FileAccess.Read);
            var contentType = Path.GetExtension(FileName).Equals(".png", StringComparison.OrdinalIgnoreCase)
                ? "image/png"
                : "image/jpeg";
            return (fileStream, contentType);
        }

        public async Task<ResultPattern<bool>> DeleteAsync(string FileName, string FolderName, CancellationToken cancellationToken = default)
        {
             if (!IsSafeStoredPath(FileName, FolderName))
             {
                 return ResultPattern<bool>.Fail("File path is not allowed.");
             }

             var filepath= Path.Combine(webHost.ContentRootPath, FolderName, FileName);
            try
            {
                if(!File.Exists(filepath))
                {
                    return ResultPattern<bool>.NotFound($"File '{FileName}' not found in folder '{FolderName}'.");
                }
                File.Delete(filepath);
                return ResultPattern<bool>.Ok(true);
            }
            catch (Exception)
            {
                return ResultPattern<bool>.Fail("The file could not be deleted.");
            }
        }

        private static bool IsAllowedFolder(string folderName) =>
            string.Equals(folderName, "MembersPhoto", StringComparison.Ordinal);

        private static bool IsSafeStoredPath(string fileName, string folderName) =>
            IsAllowedFolder(folderName)
            && !string.IsNullOrWhiteSpace(fileName)
            && string.Equals(Path.GetFileName(fileName), fileName, StringComparison.Ordinal)
            && (Path.GetExtension(fileName).Equals(".jpg", StringComparison.OrdinalIgnoreCase)
                || Path.GetExtension(fileName).Equals(".jpeg", StringComparison.OrdinalIgnoreCase)
                || Path.GetExtension(fileName).Equals(".png", StringComparison.OrdinalIgnoreCase));

        
    }
}
