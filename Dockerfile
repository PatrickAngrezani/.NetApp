# stage 1: build
# use .NET SDK image (compile) 
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# copy just .csproj file and restore dep
COPY TesteApp.csproj ./
RUN dotnet restore

# copy remaining code and publish (generate optimized build)
COPY . .
RUN dotnet publish -c Release -o /app/publish

# stage 2: runtime 
# use sdk image to database update
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS runtime
WORKDIR /app

# install dotnet-ef globaly
RUN dotnet tool install --global dotnet-ef --version 9.0.10
ENV PATH="$PATH:/root/.dotnet/tools"

# copy the published artifacts from the previous step.
COPY --from=build /app/publish .

# init app
ENTRYPOINT ["dotnet", "TesteApp.dll"]
