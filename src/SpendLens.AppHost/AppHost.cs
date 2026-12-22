var builder = DistributedApplication.CreateBuilder(args);

var sql = builder.AddSqlServer("sql")
    .WithLifetime(ContainerLifetime.Persistent);
var db = sql.AddDatabase("spendlensdb");

var storage = builder.AddAzureStorage("storage").RunAsEmulator();
var blobs = storage.AddBlobs("blobs");

builder.AddDotnetProject("api", "../SpendLens.Api/SpendLens.Api.csproj")
    .WithReference(db)
    .WithReference(blobs)
    .WaitFor(db)
    .WaitFor(blobs)
    .WithExternalHttpEndpoints();

builder.Build().Run();