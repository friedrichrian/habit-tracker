FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files to restore dependencies
COPY HabitTracker.sln ./
COPY HabitTracker.Domain/HabitTracker.Domain.csproj HabitTracker.Domain/
COPY HabitTracker.Application/HabitTracker.Application.csproj HabitTracker.Application/
COPY HabitTracker.Infrastructure/HabitTracker.Infrastructure.csproj HabitTracker.Infrastructure/
COPY HabitTracker.Shared/HabitTracker.Shared.csproj HabitTracker.Shared/
COPY HabitTracker.API/HabitTracker.API.csproj HabitTracker.API/
COPY HabitTracker.Web/HabitTracker.Web.csproj HabitTracker.Web/

RUN dotnet restore HabitTracker.API/HabitTracker.API.csproj

# Copy the rest of the source code and build
COPY . .
WORKDIR /src/HabitTracker.API
RUN dotnet build -c Release -o /app/build

FROM build AS publish
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=publish /app/publish .

# Railway provides the PORT environment variable
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "HabitTracker.API.dll"]
