# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/JG.MetaExchange.Api/*.csproj", "JG.MetaExchange.Api/"]
COPY ["src/JG.MetaExchange.Core/*.csproj", "JG.MetaExchange.Core/"]
COPY ["src/JG.MetaExchange.DataAccess/*.csproj", "JG.MetaExchange.DataAccess/"]
COPY ["src/JG.MetaExchange.Shared/*.csproj", "JG.MetaExchange.Shared/"]
COPY ./src/. .
RUN dotnet restore "./JG.MetaExchange.Api/JG.MetaExchange.Api.csproj"
WORKDIR "/src/JG.MetaExchange.Api"
RUN dotnet build "./JG.MetaExchange.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build --no-restore

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./JG.MetaExchange.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "JG.MetaExchange.Api.dll"]