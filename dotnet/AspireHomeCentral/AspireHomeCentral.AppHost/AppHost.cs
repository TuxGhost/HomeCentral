var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.HomeCentral>("homecentral");
builder.Build().Run();

