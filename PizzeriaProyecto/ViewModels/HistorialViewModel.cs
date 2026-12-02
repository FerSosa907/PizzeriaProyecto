using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using PizzeriaProyecto.Data;
using PizzeriaProyecto.Models;

namespace PizzeriaProyecto.ViewModels;

public class HistorialViewModel : INotifyPropertyChanged
{
    private readonly IDbContextFactory<PizzeriaBdContext> _factory;

    private Pedido? _pedidoSeleccionado;

    public ObservableCollection<Pedido> Pedidos { get; set; }
        = new();

    public ObservableCollection<ProductoVendido> ProductosVendidos { get; set; }
        = new();

    public Pedido? PedidoSeleccionado
    {
        get => _pedidoSeleccionado;
        set
        {
            _pedidoSeleccionado = value;

            PropertyChanged?.Invoke(this,
                new PropertyChangedEventArgs(nameof(PedidoSeleccionado)));
        }
    }

    public ICommand ActualizarCommand { get; }
    public ICommand VerDetalleCommand { get; }

    public HistorialViewModel(
        IDbContextFactory<PizzeriaBdContext> factory)
    {
        _factory = factory;

        ActualizarCommand = new Command(
            async () => await CargarHistorialAsync());

        VerDetalleCommand = new Command(
            async () => await VerDetalleAsync());
    }

    public async Task CargarHistorialAsync()
    {
        try
        {
            using var context = _factory.CreateDbContext();

            var pedidos = await context.Pedidos
                .Where(p => p.Estado == "Entregado" ||
                            p.Estado == "Cancelado")
                .OrderByDescending(p => p.IdPedido)
                .ToListAsync();

            var productos = await (
                from pr in context.Productos
                join d in context.DetallePedidos
                    on pr.IdProducto equals d.IdProducto
                join p in context.Pedidos
                    on d.IdPedido equals p.IdPedido
                where p.Estado == "Entregado"
                group d by new
                {
                    pr.IdProducto,
                    pr.Nombre
                } into g
                orderby g.Sum(d => d.Cantidad) descending
                select new ProductoVendido
                {
                    Nombre = g.Key.Nombre,
                    Cantidad = g.Sum(d => d.Cantidad),
                    TotalVentas = g.Sum(d =>
                        d.Cantidad * d.PrecioUnitario)
                }
            ).ToListAsync();

            PedidoSeleccionado = null;

            Pedidos.Clear();

            foreach (var pedido in pedidos)
            {
                Pedidos.Add(pedido);
            }

            ProductosVendidos.Clear();

            foreach (var producto in productos)
            {
                ProductosVendidos.Add(producto);
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync(
                "Error", ex.Message, "Aceptar");
        }
    }

    private async Task VerDetalleAsync()
    {
        if (PedidoSeleccionado == null)
        {
            await Shell.Current.DisplayAlertAsync(
                "Aviso", "Selecciona un pedido", "Aceptar");

            return;
        }

        int id = PedidoSeleccionado.IdPedido;

        await Shell.Current.GoToAsync(
            $"DetallePedido?IdPedido={id}");
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}

public class ProductoVendido
{
    public string Nombre { get; set; } = string.Empty;

    public int Cantidad { get; set; }

    public decimal TotalVentas { get; set; }
}
