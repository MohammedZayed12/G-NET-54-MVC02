using GymManagment.Busniess.ResultPattern;


namespace GymManagment.Busniess.Attatchments
{
    public interface IAttatchmentServices
    {
        // i can use stream rather than IFormFile but i will use IFormFile because it is more convenient for the user to upload files from the web
        Task<ResultPattern<string>> UploadAsync(Stream file,string FileName,string FolderName ,CancellationToken ct = default);
        (Stream stream,string contentType)? Get(string FileName,string FolderName ,CancellationToken cancellationToken = default);
        Task<ResultPattern<bool>> DeleteAsync(string FileName,string FolderName ,CancellationToken cancellationToken = default);
    }
}
