FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 5003

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

COPY ["notification.Domain/notification.Domain.csproj", "notification.Domain/"]
COPY ["Notification.Application/Notification.Application.csproj", "Notification.Application/"]
COPY ["notification.Infrastructure/notification.Infrastructure.csproj", "notification.Infrastructure/"]
COPY ["notification.API/notification.API.csproj", "notification.API/"]
RUN dotnet restore "./notification.API/notification.API.csproj"

COPY . .
WORKDIR "/src/notification.API"
RUN dotnet build "./notification.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./notification.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "notification.API.dll"]
