using PizzeriaProyecto.ViewModels;

namespace PizzeriaProyecto.Views;

public partial class DetallePedidoPage : ContentPage, IQueryAttributable
{
    private readonly DetallePedidoViewModel _viewModel;

    private int _idPedido;

    public DetallePedidoPage(DetallePedidoViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;

        BindingContext = _viewModel;
    }

    public void ApplyQueryAttributes(
        IDictionary<string, object> query)
    {
        if (query.TryGetValue("IdPedido", out var valor))
        {
            int.TryParse(valor?.ToString(), out _idPedido);
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_idPedido > 0)
        {
            await _viewModel.CargarDetalleAsync(_idPedido);
        }
    }
}