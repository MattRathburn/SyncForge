# Run from repo root

ndotnet restore
# Run dotnet-format (local/global) - fail if changes are required
dotnet tool run dotnet-format -- --verify-no-changes
# Build to see analyzer diagnostics
dotnet build
