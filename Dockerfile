# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["backend/NutriPlan.Api/NutriPlan.Api.csproj", "backend/NutriPlan.Api/"]
RUN dotnet restore "backend/NutriPlan.Api/NutriPlan.Api.csproj"

COPY . .
WORKDIR /src/backend/NutriPlan.Api
RUN dotnet publish "NutriPlan.Api.csproj" \
    --configuration Release \
    --output /app/publish \
    --no-restore \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://0.0.0.0:8080
EXPOSE 8080

COPY --from=build /app/publish .

# Render provides PORT at runtime. Use 8080 as a local/default fallback.
ENTRYPOINT ["sh", "-c", "exec dotnet NutriPlan.Api.dll --urls http://0.0.0.0:${PORT:-8080}"]
