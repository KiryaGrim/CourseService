FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY ["CourseService/CourseService.Presentation/CourseService.Presentation.csproj", "CourseService/CourseService.Presentation/"]

RUN dotnet restore "CourseService/CourseService.Presentation/CourseService.Presentation.csproj"

COPY . .

WORKDIR "/src/CourseService/CourseService.Presentation"
RUN dotnet publish "CourseService.Presentation.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "CourseService.Presentation.dll"]