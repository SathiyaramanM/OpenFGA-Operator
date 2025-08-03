using KubeOps.Operator;

using Microsoft.Extensions.Hosting;

var builder = Host.CreateApplicationBuilder(args);

builder.Services
    .AddKubernetesOperator()
#if DEBUG
    .AddCrdInstaller(c =>
    {
        // Careful, this can be very destructive.
        // c.OverwriteExisting = true;
        // c.DeleteOnShutdown = true;
    })
#endif
    .RegisterComponents();

using var host = builder.Build();
await host.RunAsync();
