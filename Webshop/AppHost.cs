var builder = DistributedApplication.CreateBuilder(args);
builder.AddProject <Projects.WebShop_App>("ui-shell"); //für neues Projekt neu Builden


builder.AddContainer("module-storage", "nginx")
    .WithBindMount("/c/Users/mario/RiderProjects/Webshop/Webshop/modules", "/usr/share/nginx/html/modules")
    .WithEndpoint(8080, 80);



builder.Build().Run();