# HR Management System — open-book lab
Requirements: .NET 8 SDK, MySQL 8, Node.js 20+ (prefer 22), internet for package restore. Separate React application supplied because existing app was not attached.

## Backend (terminal 1)
Edit backend/appsettings.json and replace YOUR_PASSWORD with your local MySQL root password. Then:
```
cd backend
dotnet restore
dotnet tool install --global dotnet-ef --version 8.0.13
# If already installed, use a compatible EF 8 tool or update to 8.0.13.
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run --urls http://localhost:5000
```
Swagger: http://localhost:5000/swagger . The migration creates hrms, two entity tables and EF migration history, and seeds IT and HR departments. Do not run migrations add again if already generated.

## Frontend (terminal 2)
```
cd frontend
npm install
npm run dev
```
Open http://localhost:5173 . Login: admin / Admin@123. Create employee using seeded department. Edit, search, delete; create/edit/delete department. Department deletion is blocked while employees reference it.

## API test
POST /api/Auth/login with {"username":"admin","password":"Admin@123"}. Copy token (without Bearer prefix) into Swagger Authorize. GET /api/Employee and /api/Department return 200. POST returns 201, PUT/DELETE 204, unknown ID 404, invalid data 400, no/expired token 401, constraint conflict 409. GET /api/Employee/{id} reads a single record. Example POST employee: {"name":"Asha","salary":45000,"departmentId":1}. Both CRUD controllers require JWT.

## Design and limitations
Controllers use constructor injection; services use EF async methods and tracked updates. Authentication uses configured demo credentials (no third business table); Task.FromResult is only for the lab async signature, not genuine asynchronous I/O. JWT expires after one hour; frontend clears token on a 401 or logout. Session storage is for demo only. Before public deployment use HTTPS, real user store with password hashing, secret management and stronger token storage/security. Do not commit real database passwords. No SDK or MySQL was available in the generation environment, so runtime integration is not verified. Migrations are generated locally with the commands above. To merge into existing React app, reuse the API helper, routes and components, and configure CORS for its origin.
