
# Step 1: Use the heavy SDK image to build the app
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy the project file and restore dependencies
COPY ["DinoAPI.csproj", "./"]
RUN dotnet restore "DinoAPI.csproj"

# Copy the rest of the code and build it
COPY . .
RUN dotnet publish "DinoAPI.csproj" -c Release -o /app/publish


# Step 2: Use the lighter ASP.NET runtime image to actually run the app. 
# This keeps the final container small!
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "DinoAPI.dll"]