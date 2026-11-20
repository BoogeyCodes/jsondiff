# Build and run the JSONDiff Studio web app.
# The CLI still ships as a .NET global tool (jsondiff-cli); this image serves the studio.
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Restore against just the project files first so layers cache well.
COPY JsonDiff.sln ./
COPY src/JsonDiff.Core/JsonDiff.Core.csproj src/JsonDiff.Core/
COPY src/JsonDiff/JsonDiff.csproj src/JsonDiff/
COPY src/JsonDiff.Web/JsonDiff.Web.csproj src/JsonDiff.Web/
COPY tests/JsonDiff.Tests/JsonDiff.Tests.csproj tests/JsonDiff.Tests/
COPY tests/JsonDiff.Web.Tests/JsonDiff.Web.Tests.csproj tests/JsonDiff.Web.Tests/
RUN dotnet restore src/JsonDiff.Web/JsonDiff.Web.csproj

COPY . .
RUN dotnet publish src/JsonDiff.Web/JsonDiff.Web.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app ./
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "JsonDiff.Web.dll"]
