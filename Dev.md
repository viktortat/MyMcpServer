[Создание минимального сервера MCP с помощью C# и публикация в NuGet](https://learn.microsoft.com/ru-ru/dotnet/ai/quickstarts/build-mcp-server)  

dotnet pack -c Release

https://www.nuget.org/account/apikeys
dotnet nuget push bin/Release/*.nupkg --api-key <your-api-key> --source https://api.nuget.org/v3/index.json