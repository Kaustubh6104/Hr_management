using HRMS.Models;
using Microsoft.EntityFrameworkCore;
namespace HRMS.Repository;
public class HrContext(DbContextOptions<HrContext> options):DbContext(options) {
 public DbSet<Employee> Employees => Set<Employee>();
 public DbSet<Department> Departments => Set<Department>();
 protected override void OnModelCreating(ModelBuilder b) {
  b.Entity<Employee>().Property(e=>e.Salary).HasPrecision(12,2);
  b.Entity<Employee>().HasOne<Department>().WithMany().HasForeignKey(e=>e.DepartmentId).OnDelete(DeleteBehavior.Restrict);
  b.Entity<Department>().HasData(new Department{DepartmentId=1,DepartmentName="IT"},new Department{DepartmentId=2,DepartmentName="HR"});
 }
}
