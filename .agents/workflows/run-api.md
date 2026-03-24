---
description: Start the .NET Backend API and open Swagger in the browser
---
This workflow automatically starts the backend server and opens the Swagger API documentation.

// turbo-all
1. Start the application and open Swagger
```powershell
cd c:\Users\user\source\repos\graduation-project-backend-clone-lastupdate\API
Start-Process "https://localhost:7065/swagger"
dotnet run --launch-profile "https"
```
