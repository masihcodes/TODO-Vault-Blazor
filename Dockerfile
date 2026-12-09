FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY TODOs.API/TODOs.API.csproj TODOs.API/
COPY TODOs.Models/TODOs.Models.csproj TODOs.Models/
RUN dotnet restore TODOs.API/TODOs.API.csproj

COPY TODOs.API/ TODOs.API/
COPY TODOs.Models/ TODOs.Models/
RUN dotnet publish TODOs.API/TODOs.API.csproj -c Release --no-restore -o /publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /publish/ .
ENV ASPNETCORE_URLS=http://0.0.0.0:10000
EXPOSE 10000
ENTRYPOINT ["dotnet", "TODOs.API.dll"]