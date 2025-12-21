# --- build ---
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copia a solução inteira (ajuste se seu repo não tiver .sln)
COPY . .

# Restore + Build
RUN dotnet restore
RUN dotnet publish src/Transactions/CashFlow.Transactions.Api/CashFlow.Transactions.Api.csproj -c Release -o /app/publish

# --- runtime ---
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
EXPOSE 8080

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
ENTRYPOINT ["dotnet", "CashFlow.Transactions.Api.dll"]
