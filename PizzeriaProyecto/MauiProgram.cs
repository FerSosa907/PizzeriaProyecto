using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using PizzeriaProyecto.Data;
using PizzeriaProyecto.Interfaces;
using PizzeriaProyecto.Repositories;
using PizzeriaProyecto.Services;
using PizzeriaProyecto.ViewModels;
using PizzeriaProyecto.Views;

namespace PizzeriaProyecto
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();

#endif
            string conexion = @"Server=FERS907\MSSQLSERVER03;Database=PizzeriaBD;Trusted_Connection=True;TrustServerCertificate=True;";

            builder.Services.AddDbContextFactory<PizzeriaBdContext>(options =>
            {
                options.UseSqlServer(conexion);
            });

            builder.Services.AddTransient(
                typeof(IRepositorio<>),typeof(Repositorio<>));

            builder.Services.AddTransient<ProductoViewModel>();

            builder.Services.AddTransient<ProductosPage>();


            builder.Services.AddTransient<NuevoPedidoViewModel>();

            builder.Services.AddTransient<NuevoPedidoPage>();


            builder.Services.AddSingleton<IPreparacionService, PreparacionService>();


            builder.Services.AddSingleton<PedidosViewModel>();

            builder.Services.AddTransient<PedidosPage>();


            builder.Services.AddTransient<HistorialViewModel>();
            builder.Services.AddTransient<HistorialPage>();

            builder.Services.AddTransient<DetallePedidoViewModel>();
            builder.Services.AddTransient<DetallePedidoPage>();


            return builder.Build();
        }
    }
}
