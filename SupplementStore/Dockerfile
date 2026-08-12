FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY SupplementStore.sln .
COPY SupplementStore/SupplementStore.API.csproj SupplementStore/
COPY SupplementStore.Application/SupplementStore.Application.csproj SupplementStore.Application/
COPY SupplementStore.Domain/SupplementStore.Domain.csproj SupplementStore.Domain/
COPY SupplementStore.Infrastructure/SupplementStore.Infrastructure.csproj SupplementStore.Infrastructure/

RUN dotnet restore

COPY . .
RUN dotnet publish SupplementStore/SupplementStore.API.csproj -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "SupplementStore.API.dll"]
