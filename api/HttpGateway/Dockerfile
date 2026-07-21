FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["HttpGateway/HttpGateway.csproj", "HttpGateway/"]
RUN dotnet restore "HttpGateway/HttpGateway.csproj"

COPY . .
WORKDIR "/src/HttpGateway"
RUN dotnet build "HttpGateway.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "HttpGateway.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "HttpGateway.dll"]