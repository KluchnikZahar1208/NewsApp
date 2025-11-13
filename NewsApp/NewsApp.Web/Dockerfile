# Этап сборки
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Копируем csproj файлы
COPY ["NewsApp.Web/NewsApp.Web.csproj", "NewsApp.Web/"]
COPY ["NewsApp.Infrastructure/NewsApp.Infrastructure.csproj", "NewsApp.Infrastructure/"]
COPY ["NewsApp.Application/NewsApp.Application.csproj", "NewsApp.Application/"]
COPY ["NewsApp.Domain/NewsApp.Domain.csproj", "NewsApp.Domain/"]

# Восстанавливаем зависимости
RUN dotnet restore "NewsApp.Web/NewsApp.Web.csproj"

# Копируем остальные файлы и публикуем
COPY . .
WORKDIR /src/NewsApp.Web
RUN dotnet publish "NewsApp.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Этап выполнения
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "NewsApp.Web.dll"]
