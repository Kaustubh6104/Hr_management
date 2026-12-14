using HRMS.Repository;
using HRMS.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using MySql.EntityFrameworkCore;

using System.Text;
var builder=WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddDbContext<HrContext>(o =>
    o.UseMySQL(
        builder.Configuration.GetConnectionString("Default")!
    )
);
builder.Services.AddScoped<IEmployeeService,EmployeeService>();
builder.Services.AddScoped<IDepartmentService,DepartmentService>();
builder.Services.AddCors(o=>o.AddPolicy("React",p=>p.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod()));
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o=>o.TokenValidationParameters=new TokenValidationParameters {ValidateIssuer=true,ValidateAudience=true,ValidateLifetime=true,ValidateIssuerSigningKey=true,ValidIssuer=builder.Configuration["Jwt:Issuer"],ValidAudience=builder.Configuration["Jwt:Audience"],IssuerSigningKey=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!)),ClockSkew=TimeSpan.Zero});
builder.Services.AddAuthorization();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o=>{o.AddSecurityDefinition("Bearer",new OpenApiSecurityScheme{Type=SecuritySchemeType.Http,Scheme="bearer",BearerFormat="JWT"});o.AddSecurityRequirement(new OpenApiSecurityRequirement{{new OpenApiSecurityScheme{Reference=new OpenApiReference{Type=ReferenceType.SecurityScheme,Id="Bearer"}},Array.Empty<string>()}});});
var app=builder.Build();
app.UseSwagger(); app.UseSwaggerUI(); app.UseCors("React"); app.UseAuthentication(); app.UseAuthorization(); app.MapControllers(); app.Run();
