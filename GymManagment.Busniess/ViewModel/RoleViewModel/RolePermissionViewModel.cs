namespace GymManagment.Busniess.ViewModel.RoleViewModel
{
    public class RolePermissionViewModel
    {
         public string RoleId { get; set; } = string.Empty;
         public string RoleName { get; set; } = string.Empty;
         public List<PermissionItemViewModel> Permissions { get; set; } = new();
    }
    public class PermissionItemViewModel
    {
        public string Name { get; set; } = string.Empty;

        public bool IsSelected { get; set; }
    }

}
