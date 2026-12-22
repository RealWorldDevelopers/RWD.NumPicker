# Build React TypeScript frontend
FROM node:26-alpine AS build-frontend
WORKDIR /src/Frontend
COPY src/Frontend/package*.json ./
RUN npm ci
COPY src/Frontend/ ./
RUN npm run build

# Base image for runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

# Image for building .NET 10 Backend
FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["src/Backend/RWD.NumPicker.Api/RWD.NumPicker.Api.csproj", "Backend/RWD.NumPicker.Api/"]
COPY ["src/Backend/RWD.NumPicker.Core/RWD.NumPicker.Core.csproj", "Backend/RWD.NumPicker.Core/"]
COPY ["src/Backend/RWD.NumPicker.Infrastructure/RWD.NumPicker.Infrastructure.csproj", "Backend/RWD.NumPicker.Infrastructure/"]
RUN dotnet restore "Backend/RWD.NumPicker.Api/RWD.NumPicker.Api.csproj"

COPY src/Backend/ Backend/
WORKDIR "/src/Backend/RWD.NumPicker.Api"
RUN dotnet build "RWD.NumPicker.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "RWD.NumPicker.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Final image
FROM base AS final
LABEL org.opencontainers.image.licenses="MIT"
WORKDIR /app
COPY --from=publish /app/publish .
COPY --from=build-frontend /src/Frontend/dist ./wwwroot
COPY LICENSE /app/LICENSE
ENTRYPOINT ["dotnet", "RWD.NumPicker.Api.dll"]
