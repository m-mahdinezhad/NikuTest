FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 5002

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["employee.Domain/employee.Domain.csproj", "employee.Domain/"]
COPY ["Employee.Application/Employee.Application.csproj", "Employee.Application/"]
COPY ["employee.Infrastructure/employee.Infrastructure.csproj", "employee.Infrastructure/"]
COPY ["Identity.Domain/Identity.Domain.csproj", "Identity.Domain/"]
COPY ["Identity.API/Identity.API.csproj", "Identity.API/"]
COPY ["employee.API/employee.API.csproj", "employee.API/"]
RUN dotnet restore "./employee.API/employee.API.csproj"

COPY . .
WORKDIR "/src/employee.API"
RUN dotnet build "./employee.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./employee.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "employee.API.dll"]
