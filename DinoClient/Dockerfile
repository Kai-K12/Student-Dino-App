FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["DinoClient.csproj", "./"]
RUN dotnet restore "DinoClient.csproj"

COPY . .
RUN dotnet publish "DinoClient.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "DinoClient.dll"]