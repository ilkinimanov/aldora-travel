# Base runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY src/AldoraTravel.API/AldoraTravel.API.csproj ./AldoraTravel.API/
COPY src/AldoraTravel.Domain/AldoraTravel.Domain.csproj ./AldoraTravel.Domain/
COPY src/AldoraTravel.Infrastructure/AldoraTravel.Infrastructure.csproj ./AldoraTravel.Infrastructure/
COPY AldoraTravel.sln ./

# Restore dependencies
RUN dotnet restore AldoraTravel.sln

# Copy everything else
COPY . .

# Build the app
WORKDIR /src/AldoraTravel.API
RUN dotnet build -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish -c Release -o /app/publish

# Development stage with dotnet-ef
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS dev
WORKDIR /src/AldoraTravel.API

# Copy all sources
COPY . .

# Install EF Core CLI globally
RUN dotnet tool install --global dotnet-ef --version 9.0.9
ENV PATH="$PATH:/root/.dotnet/tools"

# Start with hot reload
CMD ["dotnet", "watch", "run", "--project", "AldoraTravel.API.csproj", "--urls", "http://0.0.0.0:8080"]

# Production stage
FROM base AS prod
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AldoraTravel.API.dll"]
