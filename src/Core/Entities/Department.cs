namespace EmployeeManagement.Core.Entities;

/// <summary>
/// Represents a department in the organization
/// </summary>
public class Department
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public long? ManagerId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    // Navigation properties
    public User? Manager { get; set; }
    public ICollection<Employee> Employees { get; set; } = new List<Employee>();
}

