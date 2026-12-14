using HRMS.Models;
using HRMS.Repository;
using Microsoft.EntityFrameworkCore;
namespace HRMS.Services;
public interface IEmployeeService {
 Task<List<Employee>> GetAll(); Task<Employee?> Get(int id); Task<Employee> Add(Employee obj); Task<bool> Update(int id,Employee obj); Task<bool> Delete(int id);
}
public class EmployeeService(HrContext db):IEmployeeService {
 public async Task<List<Employee>> GetAll() => await db.Employees.AsNoTracking().ToListAsync();
 public async Task<Employee?> Get(int id) => await db.Employees.FindAsync(id);
 public async Task<Employee> Add(Employee obj) { if (!await db.Departments.AnyAsync(d=>d.DepartmentId==obj.DepartmentId)) throw new ArgumentException("Invalid department"); obj.EmployeeId=0; await db.Employees.AddAsync(obj); await db.SaveChangesAsync(); return obj; }
 public async Task<bool> Update(int id,Employee obj) { var existing=await Get(id); if(existing==null)return false; if (!await db.Departments.AnyAsync(d=>d.DepartmentId==obj.DepartmentId)) throw new ArgumentException("Invalid department"); existing.Name=obj.Name; existing.Salary=obj.Salary; existing.DepartmentId=obj.DepartmentId; await db.SaveChangesAsync(); return true; }
 public async Task<bool> Delete(int id) { var existing=await Get(id); if(existing==null)return false;  db.Employees.Remove(existing); await db.SaveChangesAsync(); return true; }
}
