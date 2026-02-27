var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.PublicFiguresAnalysis_Web>("publicfiguresanalysis-web");

builder.Build().Run();
