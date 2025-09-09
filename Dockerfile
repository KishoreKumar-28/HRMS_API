# Base runtime image (Windows)
FROM mcr.microsoft.com/dotnet/aspnet:9.0-nanoserver-ltsc2022 AS base
WORKDIR /app
EXPOSE 81

# Build image
FROM mcr.microsoft.com/dotnet/sdk:9.0-nanoserver-ltsc2022 AS build
WORKDIR /src

COPY ["HRMS_API/HRMS_API.csproj", "HRMS_API/"]
RUN dotnet restore "HRMS_API/HRMS_API.csproj"

COPY . .
WORKDIR "/src/HRMS_API"
RUN dotnet build "HRMS_API.csproj" -c Release -o /app/build

# Publish
FROM build AS publish
RUN dotnet publish "HRMS_API.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Final runtime container
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "HRMS_API.dll"]
