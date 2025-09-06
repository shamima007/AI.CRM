FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["src/AI.CRM.Domain/AI.CRM.Domain.csproj", "src/AI.CRM.Domain/"]
COPY ["src/AI.CRM.Application/AI.CRM.Application.csproj", "src/AI.CRM.Application/"]
COPY ["src/AI.CRM.Infrastructure/AI.CRM.Infrastructure.csproj", "src/AI.CRM.Infrastructure/"]
COPY ["src/AI.CRM.WebApi/AI.CRM.WebApi.csproj", "src/AI.CRM.WebApi/"]

RUN dotnet restore "./src/AI.CRM.WebApi/AI.CRM.WebApi.csproj" --disable-parallel
COPY . .
WORKDIR "src/AI.CRM.WebApi"

RUN dotnet publish "./AI.CRM.WebApi.csproj" -c release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
COPY --from=build /app ./

EXPOSE 8080
EXPOSE 8081

ENTRYPOINT ["dotnet", "AI.CRM.WebApi.dll"]