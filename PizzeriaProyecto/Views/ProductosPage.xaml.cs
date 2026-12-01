using PizzeriaProyecto.ViewModels;

namespace PizzeriaProyecto.Views;

public partial class ProductosPage : ContentPage
{
    private readonly ProductoViewModel _viewModel;

    public ProductosPage(ProductoViewModel viewModel)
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