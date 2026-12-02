using PizzeriaProyecto.Views;

namespace PizzeriaProyecto;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(
            "DetallePedido",
            typeof(DetallePedidoPage));
    }
}
