using HRMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
namespace HRMS.Controllers;
[ApiController,Route("api/[controller]")]
public class AuthController(IConfiguration config):ControllerBase {
 [HttpPost("login")]
 public async Task<IActionResult> Login(LoginRequest request) {
 // Demo credentials are configuration-based; no extra database table required.
 var valid=await Task.FromResult(request.Username==config["DemoLogin:Username"] && request.Password==config["DemoLogin:Password"]);
 if(!valid)return Unauthorized("Invalid credentials");
 var key=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
 var token=new JwtSecurityToken(config["Jwt:Issuer"],config["Jwt:Audience"],new[]{new Claim(ClaimTypes.Name,request.Username)},expires:DateTime.UtcNow.AddHours(1),signingCredentials:new SigningCredentials(key,SecurityAlgorithms.HmacSha256));
 return Ok(new {token=new JwtSecurityTokenHandler().WriteToken(token)});
 }
}
