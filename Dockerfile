# Build stage: restore, compile, and publish the web project
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY PearlPetal.Web/PearlPetal.Web.csproj PearlPetal.Web/
RUN dotnet restore PearlPetal.Web/PearlPetal.Web.csproj
COPY PearlPetal.Web/ PearlPetal.Web/
RUN dotnet publish PearlPetal.Web/PearlPetal.Web.csproj -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage: small image with only the ASP.NET Core runtime
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app/publish .
ENV ASPNETCORE_HTTP_PORTS=8080
ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080
ENTRYPOINT ["dotnet", "PearlPetal.Web.dll"]
