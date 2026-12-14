using HRMS.Models;
using HRMS.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
namespace HRMS.Controllers;
[ApiController, Authorize, Route("api/[controller]")]
public class DepartmentController(IDepartmentService service):ControllerBase {
 [HttpGet] public async Task<IActionResult> GetAll()=>Ok(await service.GetAll());
 [HttpGet("{id:int}")] public async Task<IActionResult> Get(int id) { var obj=await service.Get(id); return obj==null?NotFound():Ok(obj); }
 [HttpPost] public async Task<IActionResult> Post(Department obj) { try { var result=await service.Add(obj); return CreatedAtAction(nameof(Get),new {id=result.DepartmentId},result); } catch(ArgumentException e) {return BadRequest(e.Message);} catch(DbUpdateException) {return Conflict("Database constraint violation");} }
 [HttpPut("{id:int}")] public async Task<IActionResult> Put(int id,Department obj) { if(obj.DepartmentId!=0 && obj.DepartmentId!=id)return BadRequest("ID mismatch"); try {return await service.Update(id,obj)?NoContent():NotFound();} catch(ArgumentException e) {return BadRequest(e.Message);} catch(DbUpdateException) {return Conflict("Database constraint violation");} }
 [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) {try {return await service.Delete(id)?NoContent():NotFound();} catch(InvalidOperationException e) {return Conflict(e.Message);} catch(DbUpdateException) {return Conflict("Database constraint violation");} }
}
