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

- .NET 8 and Azure Functions v4 isolated worker
- Entity Framework Core 8
- React 19 and TypeScript 6
- Vite 8
- ESLint with the recommended JavaScript, TypeScript, React Hooks, and Vite React Refresh rules
- Fluent UI React Components
- TSB React Common Component Library 0.1.2

## Prerequisites

- Visual Studio 2022 or later with the Azure development and Node.js development workloads
- .NET 8 SDK or later
- Node.js 20.19 or later and npm
- Azure Functions Core Tools v4 to run the Functions project locally

## Local development setup

1. Clone the repository and switch to the `dev` branch.
2. Restore the frontend dependencies:

   ```powershell
   cd WebApp\src\rods.client
   npm install
   ```

3. To run the React client:

   ```powershell
   npm run dev
   ```

   The client runs at `http://localhost:54930`.

4. To run the Functions project, create `Rods.Functions/local.settings.json` with the required local values, including `RODSDB_CONNECTION_STRING`, and then start it with Visual Studio or Azure Functions Core Tools.

   The local Functions host runs at `http://localhost:7047`, with Swagger UI at `http://localhost:7047/api/swagger/ui`.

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
