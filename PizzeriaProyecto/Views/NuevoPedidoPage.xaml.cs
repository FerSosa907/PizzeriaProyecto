
using PizzeriaProyecto.ViewModels;

namespace PizzeriaProyecto.Views;

public partial class NuevoPedidoPage : ContentPage
{
    private readonly NuevoPedidoViewModel _viewModel;

    public NuevoPedidoPage(NuevoPedidoViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;

        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _viewModel.CargarProductosAsync();
    }
}