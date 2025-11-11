FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["TrackingService/TrackingService.csproj", "TrackingService/"]
COPY ["TrackingServiceApplication/TrackingServiceApplication.csproj", "TrackingServiceApplication/"]
COPY ["TrackingServiceInfrastructure/TrackingServiceInfrastructure.csproj", "TrackingServiceInfrastructure/"]
COPY ["TrackingServiceCore/TrackingServiceCore.csproj", "TrackingServiceCore/"]
COPY ["TrackingServiceShared/TrackingServiceShared.csproj", "TrackingServiceShared/"]
RUN dotnet restore "TrackingService/TrackingService.csproj"
COPY . .
WORKDIR "/src/TrackingService"
RUN dotnet build "./TrackingService.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./TrackingService.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "TrackingService.dll"]
