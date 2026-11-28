  
namespace GymManagment.Busniess.Attatchments
{
    public class AttatchmentRules
    {
        public const long MaxFileSizeInBytes = 5 * 1024 * 1024; // 5 MB
        public static readonly HashSet<string> AllowedFileExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            ".jpg", ".jpeg", ".png"
        };
    }
}
