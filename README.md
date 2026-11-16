# RODS React

RODS React is the modern application foundation for the Rail Occurrence Data System. The solution follows the MARSIS repository layout: shared data access and Azure Functions projects at the repository root, with the React client under `WebApp/src` and all projects available from one Visual Studio solution.

## Repository structure

```text
RODS-React/
|-- RODS.Data/                         Entity Framework data access project
|-- Rods.Functions/                    .NET isolated Azure Functions project
|-- WebApp/
|   |-- packages/                      Build-pinned TSB component package
|   `-- src/rods.client/               React and TypeScript client
|-- RODS.sln                           Visual Studio solution
`-- README.md
```

`RODS.Data` and `Rods.Functions` retain the implementation from the RODS Azure Functions repository. `Rods.Functions` references `RODS.Data` through its existing project reference.

## Technology stack

- .NET 10 LTS and Azure Functions v4 isolated worker
- Entity Framework Core 10
- React 19 and TypeScript 6
- Vite 8
- ESLint with the recommended JavaScript, TypeScript, React Hooks, and Vite React Refresh rules
- Fluent UI React Components
- TSB React Common Component Library 0.1.2

## Prerequisites

- Visual Studio with .NET 10 and Azure Functions support, plus the Azure development and Node.js development workloads
- .NET 10 SDK (the repository selects SDK `10.0.201` and permits newer .NET 10 feature bands)
- Node.js 20.19 or later and npm
- Azure Functions Core Tools v4 to run the Functions project locally
- Azurite when using `UseDevelopmentStorage=true` for local Azure Storage

### VS Code prerequisites

Install the workspace-recommended Azure Functions, C#, and Azurite extensions.
The VS Code tasks also require the `dotnet`, `func`, and `azurite` commands on `PATH`.
The Azurite extension alone does not provide the `azurite` terminal command.
If the command is missing, install the CLI with `npm install --global azurite`.

## Local development setup

1. After cloning the repository, enter its directory and switch to the `dev` branch:

   ```powershell
   cd RODS-React
   git switch dev
   ```

2. Restore the backend and frontend dependencies:

   ```powershell
  dotnet restore Rods.Functions/RODS.Functions.csproj
   cd WebApp\src\rods.client
   npm install
   cd ..\..\..
   ```

  Restore the Functions project directly so the Functions SDK also restores its generated binding-extension project.

3. Create `Rods.Functions/local.settings.json` for local backend configuration. This file is ignored by Git and must not contain production secrets.

   ```json
   {
     "IsEncrypted": false,
     "Values": {
       "AzureWebJobsStorage": "UseDevelopmentStorage=true",
       "FUNCTIONS_WORKER_RUNTIME": "dotnet-isolated",
      "ConnectionStrings__RODSAzureDB": "your-local-database-connection-string",
      "CassBaseUrl": "https://cass.example/api/",
      "WmmBaseUrl": "https://wmm.example/api/",
      "TimeReportingBaseUrl": "https://time-reporting.example/api/"
     },
     "Host": {
       "LocalHttpPort": 7048
     }
   }
   ```

   Start Azurite before the Functions host when using `UseDevelopmentStorage=true`.

  Replace the example service URLs with the actual service base URLs, including their trailing slash.
  Set `ConnectionStrings__RODSAzureDB`, `CassBaseUrl`, `WmmBaseUrl`, `TimeReportingBaseUrl`, `SSRSReportPath`, and the four `ReportName_*` settings in each Function App environment. Use deployment configuration or Key Vault references for secrets. Environment appsettings files are excluded from publish output so credentials are not bundled into deployment artifacts.
  Startup uses `FunctionsApplication.CreateBuilder(args)`, standard .NET configuration providers, and the built-in isolated-worker HTTP and JSON behavior.
  Keep local secrets in the ignored local settings file or environment variables, not tracked application settings.

## Run the application

### Run and debug Functions in VS Code

1. Open the repository root in VS Code so its shared `.vscode` configuration is loaded.
2. Configure the ignored `Rods.Functions/local.settings.json` as described above.
3. Set a breakpoint in a Function handler or the shared `RODS.Data` code.
4. Select **Debug RODS Functions (after startup)** in **Run and Debug**, then press **F5**.
5. `http://localhost:7048/api/swagger/ui` opens automatically in your default browser once the backend responds; execute a request that reaches the breakpoint.

F5 builds the Debug configuration, starts Azurite, starts the Functions host on port 7048,
and attaches the C# debugger to the isolated worker after application startup.
The browser launch waits up to two minutes for Swagger UI and reports an error if it cannot connect.
The browser task runs alongside host startup so it does not block debugger attachment.
To run without debugging, use **Tasks: Run Task** and select **run (functions)**; this also opens Swagger UI.
The **Attach to .NET Functions** configuration remains available for a host started separately
with `func start --port 7048 --dotnet-isolated-debug`.

The tasks start all three Azurite services on their default ports (10000, 10001, and 10002)
and store emulator data under `%LOCALAPPDATA%\RODS-React\Azurite`, outside the repository.
Stop any separately running Functions host or Azurite instance before using these tasks.
Use **Tasks: Terminate Task** to stop any Functions or Azurite task left running after debugging.
Database-backed requests still require access to the configured RODS database and any services they call.

### Run from terminals

Run the backend and frontend in two separate terminals. Start each command from the repository root.

### Terminal 1: Azure Functions backend

```powershell
cd Rods.Functions
dotnet run
```

The launch profile starts the Functions host on `http://localhost:7048`. Swagger UI is available at `http://localhost:7048/api/swagger/ui`.

Azure Functions Core Tools can be used directly as an alternative:

```powershell
cd Rods.Functions
func start --port 7048
```

### Terminal 2: React frontend

```powershell
cd WebApp\src\rods.client
npm run dev
```

Open `http://localhost:54931` in a browser. Vite uses `strictPort`, so it reports a port conflict instead of silently selecting another port.

| Service | Local URL |
| --- | --- |
| React client | `http://localhost:54931` |
| Azure Functions | `http://localhost:7048` |
| Swagger UI | `http://localhost:7048/api/swagger/ui` |

The TSB component package used by the client is stored under `WebApp/packages`, so a clean install does not require Azure Artifacts authentication. The tracked `.npmrc` retains the TSB feed configuration for future package upgrades.

## Build and validation

Build the backend independently:

```powershell
dotnet build Rods.Functions/RODS.Functions.csproj
```

From the repository root, build the complete Visual Studio solution:

```powershell
dotnet build RODS.sln
```

Validate the client independently when making frontend changes:

```powershell
cd WebApp\src\rods.client
npm run lint
npm run build
```

Build artifacts, local settings, installed npm packages, and IDE-specific files are excluded through the repository `.gitignore` files.
