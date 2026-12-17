# ==============================================================================
# Stage 1: Build & Publish (.NET 8 SDK)
# ==============================================================================
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Katman önbelleği için önce proje dosyalarını kopyala ve restore et
COPY Alumni.sln ./
COPY src/Alumni.Domain/Alumni.Domain.csproj src/Alumni.Domain/
COPY src/Alumni.DataAccess/Alumni.DataAccess.csproj src/Alumni.DataAccess/
COPY src/Alumni.Business/Alumni.Business.csproj src/Alumni.Business/
COPY src/Alumni.API/Alumni.API.csproj src/Alumni.API/

RUN dotnet restore src/Alumni.API/Alumni.API.csproj

# Tüm kaynak kodunu kopyala ve Release modunda yayınla
COPY src/ src/
RUN dotnet publish src/Alumni.API/Alumni.API.csproj -c Release -o /app/publish --no-restore

# ==============================================================================
# Stage 2: Runtime (.NET 8 ASP.NET Runtime)
# ==============================================================================
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# SQLite veritabanı dizinini oluştur
RUN mkdir -p /app/data

COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production
ENV PORT=8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "Alumni.API.dll"]
