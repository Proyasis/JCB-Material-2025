#Depending on the operating system of the host machines(s) that will build or run the containers, the image specified in the FROM statement may need to be changed.
#For more information, please see https://aka.ms/containercompat

FROM microsoft/dotnet:2.2-aspnetcore-runtime-nanoserver-1709 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM microsoft/dotnet:2.2-sdk-nanoserver-1709 AS build
WORKDIR /src
COPY ["Pros.RSM.UI/Pros.RSM.UI.csproj", "Pros.RSM.UI/"]
RUN dotnet restore "Pros.RSM.UI/Pros.RSM.UI.csproj"
COPY . .
WORKDIR "/src/Pros.RSM.UI"
RUN dotnet build "Pros.RSM.UI.csproj" -c Release -o /app

FROM build AS publish
RUN dotnet publish "Pros.RSM.UI.csproj" -c Release -o /app

FROM base AS final
WORKDIR /app
COPY --from=publish /app .
ENTRYPOINT ["dotnet", "Pros.RSM.UI.dll"]