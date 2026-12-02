using Ocelot.DependencyInjection;
using Ocelot.Middleware;
using Ocelot.Provider.Polly;

namespace ApiGatway
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            // Load Ocelot configuration
            builder.Configuration
                .AddJsonFile("ocelot.json",
                    optional: false,
                    reloadOnChange: true);

            // Register Ocelot services
            builder.Services
  .AddOcelot()
  .AddPolly();
            var app = builder.Build();

            await app.UseOcelot();

            app.Run();
        }
    }
}
