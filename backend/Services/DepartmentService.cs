using HRMS.Models;
using HRMS.Repository;
using Microsoft.EntityFrameworkCore;
namespace HRMS.Services;
public interface IDepartmentService {
 Task<List<Department>> GetAll(); Task<Department?> Get(int id); Task<Department> Add(Department obj); Task<bool> Update(int id,Department obj); Task<bool> Delete(int id);
}
public class DepartmentService(HrContext db):IDepartmentService {
 public async Task<List<Department>> GetAll() => await db.Departments.AsNoTracking().ToListAsync();
 public async Task<Department?> Get(int id) => await db.Departments.FindAsync(id);
 public async Task<Department> Add(Department obj) {  obj.DepartmentId=0; await db.Departments.AddAsync(obj); await db.SaveChangesAsync(); return obj; }
 public async Task<bool> Update(int id,Department obj) { var existing=await Get(id); if(existing==null)return false;  existing.DepartmentName=obj.DepartmentName; await db.SaveChangesAsync(); return true; }
 public async Task<bool> Delete(int id) { var existing=await Get(id); if(existing==null)return false; if(await db.Employees.AnyAsync(e=>e.DepartmentId==id)) throw new InvalidOperationException("Department has employees"); db.Departments.Remove(existing); await db.SaveChangesAsync(); return true; }
}
