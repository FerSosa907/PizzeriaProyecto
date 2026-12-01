using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using PizzeriaProyecto.Interfaces;
using PizzeriaProyecto.Models;
using PizzeriaProyecto.Services;

namespace PizzeriaProyecto.ViewModels;

public class NuevoPedidoViewModel : INotifyPropertyChanged
{
    private readonly IRepositorio<Producto> _repositorioProducto;
    private readonly IRepositorio<Pedido> _repositorioPedido;

    private string _nombreCliente = string.Empty;
    private ProductoBase? _productoSeleccionado;
    private string _cantidad = "1";
    private decimal _total;
    private bool _ocupado;

    public ObservableCollection<ProductoBase> Productos { get; set; }
        = new();

    public ObservableCollection<LineaPedido> Detalles { get; set; }
        = new();

    public string NombreCliente
    {
        get => _nombreCliente;
        set
        {
            _nombreCliente = value;
            OnPropertyChanged();
        }
    }

    public ProductoBase? ProductoSeleccionado
    {
        get => _productoSeleccionado;
        set
        {
            _productoSeleccionado = value;
            OnPropertyChanged();
        }
    }

    public string Cantidad
    {
        get => _cantidad;
        set
        {
            _cantidad = value;
            OnPropertyChanged();
        }
    }

    public decimal Total
    {
        get => _total;
        set
        {
            _total = value;
            OnPropertyChanged();
        }
    }

    public ICommand AgregarCommand { get; }
    public ICommand QuitarCommand { get; }
    public ICommand RegistrarCommand { get; }
    public ICommand LimpiarCommand { get; }

    public NuevoPedidoViewModel(
        IRepositorio<Producto> repositorioProducto,
        IRepositorio<Pedido> repositorioPedido)
    {
        _repositorioProducto = repositorioProducto;
        _repositorioPedido = repositorioPedido;

        AgregarCommand = new Command(
            async () => await AgregarProductoAsync());

        QuitarCommand = new Command<LineaPedido>(QuitarProducto);

        RegistrarCommand = new Command(
            async () => await RegistrarPedidoAsync());

        LimpiarCommand = new Command(Limpiar);
    }

    public async Task CargarProductosAsync()
    {
        try
        {
            var lista = await _repositorioProducto.ObtenerTodosAsync();

            Productos.Clear();

            foreach (var producto in lista)
            {
                ProductoBase productoBase;

                switch (producto.Tipo)
                {
                    case "Pizza":
                        productoBase = new Pizza();
                        break;

                    case "Bebida":
                        productoBase = new Bebida();
                        break;

                    case "Complemento":
                        productoBase = new Complemento();
                        break;

                    default:
                        continue;
                }

                productoBase.IdProducto = producto.IdProducto;
                productoBase.Nombre = producto.Nombre;
                productoBase.Precio = producto.Precio;

                Productos.Add(productoBase);
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync(
                "Error", ex.Message, "Aceptar");
        }
    }

    private async Task AgregarProductoAsync()
    {
        if (_ocupado)
            return;

        if (ProductoSeleccionado == null ||
            !int.TryParse(Cantidad, out int cantidad) ||
            cantidad <= 0)
        {
            await Shell.Current.DisplayAlertAsync(
                "Aviso",
                "Selecciona un producto y una cantidad valida",
                "Aceptar");

            return;
        }

        var detalle = new LineaPedido
        {
            IdProducto = ProductoSeleccionado.IdProducto,
            Nombre = ProductoSeleccionado.ObtenerDescripcion(),
            Cantidad = cantidad,
            PrecioUnitario = ProductoSeleccionado.Precio
        };

        Detalles.Add(detalle);

        CalcularTotal();

        ProductoSeleccionado = null;
        Cantidad = "1";
    }

    private void QuitarProducto(LineaPedido detalle)
    {
        if (_ocupado)
            return;

        if (detalle != null)
        {
            Detalles.Remove(detalle);

            CalcularTotal();
        }
    }

    private void CalcularTotal()
    {
        Total = Detalles.Sum(d => d.Subtotal);
    }

    private async Task RegistrarPedidoAsync()
    {
        if (_ocupado)
            return;

        if (string.IsNullOrWhiteSpace(NombreCliente) ||
            NombreCliente.Length > 100 ||
            Detalles.Count == 0)
        {
            await Shell.Current.DisplayAlertAsync(
                "Aviso",
                "Ingresa el nombre del cliente y agrega productos",
                "Aceptar");

            return;
        }

        if (Total > 99999999.99m)
        {
            await Shell.Current.DisplayAlertAsync(
                "Aviso", "El total supera el limite permitido", "Aceptar");

            return;
        }

        _ocupado = true;

        try
        {
            var pedido = new Pedido
            {
                NombreCliente = NombreCliente.Trim(),
                FechaPedido = DateTime.Now,
                Estado = "Pendiente",
                Total = Total
            };

            foreach (var detalle in Detalles)
            {
                pedido.DetallePedidos.Add(new DetallePedido
                {
                    IdProducto = detalle.IdProducto,
                    Cantidad = detalle.Cantidad,
                    PrecioUnitario = detalle.PrecioUnitario
                });
            }

            await _repositorioPedido.AgregarAsync(pedido);

            int idPedido = Utilidades.ObtenerId(pedido);

            LimpiarFormulario();

            await Shell.Current.DisplayAlertAsync(
                "Pedido registrado",
                $"Se registro el pedido #{idPedido}",
                "Aceptar");
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync(
                "Error", ex.Message, "Aceptar");
        }
        finally
        {
            _ocupado = false;
        }
    }

    private void Limpiar()
    {
        if (!_ocupado)
            LimpiarFormulario();
    }

    private void LimpiarFormulario()
    {
        NombreCliente = string.Empty;
        ProductoSeleccionado = null;
        Cantidad = "1";
        Detalles.Clear();
        Total = 0;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged(
        [CallerMemberName] string? propiedad = null)
    {
        PropertyChanged?.Invoke(
            this, new PropertyChangedEventArgs(propiedad));
    }
}

public class LineaPedido
{
    public int IdProducto { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public int Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }

    public decimal Subtotal => Cantidad * PrecioUnitario;
}
