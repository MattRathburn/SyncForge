var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.SF_Api>("sf-api");

builder.AddProject<Projects.SF_Auth>("sf-auth");

builder.AddProject<Projects.SF_Identity>("sf-identity");

builder.AddProject<Projects.SF_Logging>("sf-logging");

builder.Build().Run();
