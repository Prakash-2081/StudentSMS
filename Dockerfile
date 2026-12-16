
# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY ["StudentManagementSystem/StudentAPI/StudentAPI.csproj", "StudentManagementSystem/StudentAPI/"]

RUN dotnet restore "StudentManagementSystem/StudentAPI/StudentAPI.csproj"

COPY . .

WORKDIR /src/StudentManagementSystem/StudentAPI

RUN dotnet publish "StudentAPI.csproj" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080

ENV ASPNETCORE_URLS=http://+:8080

ENTRYPOINT ["dotnet", "StudentAPI.dll"]
