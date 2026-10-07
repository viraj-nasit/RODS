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

## Local development setup

1. After cloning the repository, enter its directory and switch to the `dev` branch:

   ```powershell
   cd RODS-React
   git switch dev
   ```

2. Restore the backend and frontend dependencies:

   ```powershell
   dotnet restore RODS.sln
   cd WebApp\src\rods.client
   npm install
   cd ..\..\..
   ```

3. Create `Rods.Functions/local.settings.json` for local backend configuration. This file is ignored by Git and must not contain production secrets.

   ```json
   {
     "IsEncrypted": false,
     "Values": {
       "AzureWebJobsStorage": "UseDevelopmentStorage=true",
       "FUNCTIONS_WORKER_RUNTIME": "dotnet-isolated",
       "RODSDB_CONNECTION_STRING": "your-local-database-connection-string"
     },
     "Host": {
       "LocalHttpPort": 7048
     }
   }
   ```

   Start Azurite before the Functions host when using `UseDevelopmentStorage=true`.

## Run the application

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
