using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;
using System.ComponentModel;
using Microsoft.EntityFrameworkCore;
using PizzeriaProyecto.Data;
using PizzeriaProyecto.Models;

namespace PizzeriaProyecto.ViewModels;

public class DetallePedidoViewModel : INotifyPropertyChanged
{
    private readonly IDbContextFactory<PizzeriaBdContext> _factory;

    private Pedido? _pedido;

    public Pedido? Pedido
    {
        get => _pedido;
        set
        {
            _pedido = value;

            PropertyChanged?.Invoke(this,
                new PropertyChangedEventArgs(nameof(Pedido)));
        }
    }

    public ObservableCollection<DetalleConsulta> Detalles { get; set; }
        = new();

    public DetallePedidoViewModel(
        IDbContextFactory<PizzeriaBdContext> factory)
    {
        _factory = factory;
    }

    public async Task CargarDetalleAsync(int idPedido)
    {
        try
        {
            using var context = _factory.CreateDbContext();

            Pedido = await context.Pedidos
                .FindAsync(idPedido);

            var detalles = await (
                from p in context.Pedidos
                join d in context.DetallePedidos
                    on p.IdPedido equals d.IdPedido
                join pr in context.Productos
                    on d.IdProducto equals pr.IdProducto
                where p.IdPedido == idPedido
                select new DetalleConsulta
                {
                    Nombre = pr.Nombre,
                    Cantidad = d.Cantidad,
                    PrecioUnitario = d.PrecioUnitario,
                    Subtotal = d.Cantidad * d.PrecioUnitario
                }
            ).ToListAsync();

            Detalles.Clear();

            foreach (var detalle in detalles)
            {
                Detalles.Add(detalle);
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync(
                "Error", ex.Message, "Aceptar");
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}

public class DetalleConsulta
{
    public string Nombre { get; set; } = string.Empty;

    public int Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }

    public decimal Subtotal { get; set; }
}
