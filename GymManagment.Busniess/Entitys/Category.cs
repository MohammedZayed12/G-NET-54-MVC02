 
namespace GymManagment.Busniess.Entitys;

public class Category : BaseEntity
{
    public string Name { get; set; } = null!;
    public string Description { get; set; } = null!;
    public ICollection<Session> sessions { get; set; } = [];
    public ICollection<Product> Products { get; set; } = [];
}