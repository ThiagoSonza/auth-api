# Use the official .NET SDK image to build the app
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy all project files (csproj, sln, etc.)
COPY . ./

# Restore dependencies for the Worker project
RUN dotnet restore ./Worker/Worker.csproj   
RUN dotnet publish ./Worker/Worker.csproj -c "Release" -o /app/publish --no-restore

# Build runtime image
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine-extra AS runtime
WORKDIR /app

ENV TZ=America/Sao_Paulo \
    LANG=pt_BR.UTF-8 \
    DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=0
    
# Copy the published output from the build stage
COPY --from=build /app/publish .

EXPOSE 8080
ENTRYPOINT ["dotnet", "Worker.dll"]