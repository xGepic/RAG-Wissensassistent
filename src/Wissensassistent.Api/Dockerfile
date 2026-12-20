FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY src/Wissensassistent.Core/ src/Wissensassistent.Core/
COPY src/Wissensassistent.Api/ src/Wissensassistent.Api/
RUN dotnet publish src/Wissensassistent.Api -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
COPY --from=build /app .
ENTRYPOINT ["dotnet", "Wissensassistent.Api.dll"]
