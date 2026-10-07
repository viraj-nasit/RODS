# Frontend packages

This directory contains the build-pinned TSB React Common Component Library package used by the RODS client. The package is vendored so clean local and CI builds do not require an authenticated Azure Artifacts session.

When upgrading, download or pack the approved `@tsb/common-components` release, replace the package archive, and update the dependency in `WebApp/src/rods.client/package.json`.
