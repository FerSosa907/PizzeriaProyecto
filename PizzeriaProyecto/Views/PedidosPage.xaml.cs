using PizzeriaProyecto.ViewModels;

namespace PizzeriaProyecto.Views;

public partial class PedidosPage : ContentPage
{
    private readonly PedidosViewModel _viewModel;

    public PedidosPage(PedidosViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;

        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _viewModel.CargarPedidosAsync();
    }
}