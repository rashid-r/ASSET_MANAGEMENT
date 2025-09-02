using ASSET_MANAGEMENT.Application.Interface.IRepository;
using ASSET_MANAGEMENT.Application.Interface.IService;
using ASSET_MANAGEMENT.Application.Service;
using ASSET_MANAGEMENT.Infrastructure.Repositories;

namespace ADO_CRUD
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddScoped<IDepreciationMethodService, DepreciationMethodService>();
            builder.Services.AddScoped<IDepreciationMethodRepository, DepreciationMethodRepository>();
            builder.Services.AddScoped<IAssetDepreciationRepository, AssetDepreciationRepository>();
            builder.Services.AddScoped<IAssetDepreciationService, AssetDepreciationService>();

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
