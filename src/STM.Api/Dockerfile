FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG NUGET_SOURCE
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
RUN dotnet nuget add source "$NUGET_SOURCE" --name private

COPY ["src/STM.Api/STM.Api.csproj", "src/STM.Api/"]
COPY ["src/STM.Application/STM.Application.csproj", "src/STM.Application/"]
COPY ["src/STM.Domain/STM.Domain.csproj", "src/STM.Domain/"]
COPY ["src/STM.Infrastructure/STM.Infrastructure.csproj", "src/STM.Infrastructure/"]
RUN dotnet restore "src/STM.Api/STM.Api.csproj"
COPY . .
WORKDIR "/src/src/STM.Api"
RUN dotnet build "STM.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "STM.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "STM.Api.dll"]
