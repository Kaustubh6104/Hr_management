using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace HRMS.Models;
[Table("Employee")]
public class Employee {
 public int EmployeeId {get;set;}
 [Required, StringLength(100)] public string Name {get;set;} = "";
 [Range(typeof(decimal), "0", "9999999999.99")] public decimal Salary {get;set;}
 [Range(1,int.MaxValue)] public int DepartmentId {get;set;}
}
[Table("Department")]
public class Department {
 public int DepartmentId {get;set;}
 [Required, StringLength(100)] public string DepartmentName {get;set;} = "";
}
public record LoginRequest([Required] string Username,[Required] string Password);
