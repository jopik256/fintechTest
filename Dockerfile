FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY ["fintechTest/fintechTest.csproj", "fintechTest/"]
RUN dotnet restore "fintechTest/fintechTest.csproj"
COPY . .
WORKDIR "/src/fintechTest"
RUN dotnet build "fintechTest.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "fintechTest.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "fintechTest.dll"]