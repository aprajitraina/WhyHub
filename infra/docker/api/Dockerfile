FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["apps/api/Directory.Build.props", "apps/api/"]
COPY ["apps/api/Directory.Build.targets", "apps/api/"]
COPY ["apps/api/WhyHub.slnx", "apps/api/"]
COPY ["apps/api/src/WhyHub.SharedKernel/WhyHub.SharedKernel.csproj", "apps/api/src/WhyHub.SharedKernel/"]
COPY ["apps/api/src/WhyHub.Domain/WhyHub.Domain.csproj", "apps/api/src/WhyHub.Domain/"]
COPY ["apps/api/src/WhyHub.Application/WhyHub.Application.csproj", "apps/api/src/WhyHub.Application/"]
COPY ["apps/api/src/WhyHub.Infrastructure/WhyHub.Infrastructure.csproj", "apps/api/src/WhyHub.Infrastructure/"]
COPY ["apps/api/src/WhyHub.Api/WhyHub.Api.csproj", "apps/api/src/WhyHub.Api/"]

RUN dotnet restore "apps/api/src/WhyHub.Api/WhyHub.Api.csproj"

COPY apps/api/ apps/api/
WORKDIR /src/apps/api/src/WhyHub.Api
RUN dotnet publish "WhyHub.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
RUN apt-get update \
    && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*
EXPOSE 8080
ENV ASPNETCORE_URLS=http://+:8080
COPY --from=build /app/publish .
HEALTHCHECK --interval=30s --timeout=10s --start-period=20s --retries=3 \
    CMD curl -f http://localhost:8080/health || exit 1
ENTRYPOINT ["dotnet", "WhyHub.Api.dll"]
