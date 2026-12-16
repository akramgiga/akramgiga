FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore Alborsa.Api/Alborsa.Api.csproj
RUN dotnet publish Alborsa.Api/Alborsa.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
RUN addgroup --system app && adduser --system --ingroup app app
COPY --from=build /app/publish .
USER app
ENTRYPOINT ["dotnet", "Alborsa.Api.dll"]
