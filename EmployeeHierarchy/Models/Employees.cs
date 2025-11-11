namespace EmployeeHierarchy.Models
{
    public class Employees
    {
        public int Id { get; set; }
        public int? ManagerId { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
