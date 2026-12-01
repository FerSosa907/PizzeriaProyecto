using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Microsoft.EntityFrameworkCore;
using PizzeriaProyecto.Interfaces;
using PizzeriaProyecto.Models;
using PizzeriaProyecto.Services;

namespace PizzeriaProyecto.ViewModels;

public class ProductoViewModel : INotifyPropertyChanged
{
    private readonly IRepositorio<Producto> _repositorio;

    private string _nombre = string.Empty;
    private string _precio = string.Empty;
    private string _tipo = "Pizza";
    private Producto? _productoSeleccionado;
    private bool _ocupado;

    public ObservableCollection<Producto> Productos { get; set; } = new();

    public List<string> Tipos { get; set; } = new()
    {
        "Pizza",
        "Bebida",
        "Complemento"
    };

    public string Nombre
    {
        get => _nombre;
        set
        {
            _nombre = value;
            OnPropertyChanged();
        }
    }

    public string Precio
    {
        get => _precio;
        set
        {
            _precio = value;
            OnPropertyChanged();
        }
    }

    public string Tipo
    {
        get => _tipo;
        set
        {
            _tipo = value;
            OnPropertyChanged();
        }
    }

    public Producto? ProductoSeleccionado
    {
        get => _productoSeleccionado;
        set
        {
            _productoSeleccionado = value;
            OnPropertyChanged();

            if (value != null)
            {
                Nombre = value.Nombre;
                Precio = value.Precio.ToString("0.00");
                Tipo = value.Tipo;
            }
        }
    }

    public ICommand GuardarCommand { get; }
    public ICommand ActualizarCommand { get; }
    public ICommand EliminarCommand { get; }
    public ICommand LimpiarCommand { get; }

    public ProductoViewModel(IRepositorio<Producto> repositorio)
    {
        _repositorio = repositorio;

        GuardarCommand = new Command(async () => await GuardarAsync());
        ActualizarCommand = new Command(async () => await ActualizarAsync());
        EliminarCommand = new Command(async () => await EliminarAsync());
        LimpiarCommand = new Command(Limpiar);
    }

    public async Task CargarProductosAsync()
    {
        try
        {
            var lista = await _repositorio.ObtenerTodosAsync();

            Productos.Clear();

            foreach (var producto in lista)
            {
                Productos.Add(producto);
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync(
                "Error", ex.Message, "Aceptar");
        }
    }

    private bool ValidarDatos()
    {
        return !string.IsNullOrWhiteSpace(Nombre)
            && Nombre.Length <= 100
            && decimal.TryParse(Precio, out decimal precio)
            && precio > 0
            && precio <= 99999999.99m
            && Tipos.Contains(Tipo);
    }

    private async Task GuardarAsync()
    {
        if (_ocupado)
            return;

        if (!ValidarDatos())
        {
            await Shell.Current.DisplayAlertAsync(
                "Aviso", "Verifica los datos del producto", "Aceptar");
            return;
        }

        _ocupado = true;

        try
        {
            var producto = new Producto
            {
                Nombre = Nombre.Trim(),
                Precio = decimal.Parse(Precio),
                Tipo = Tipo
            };

            await _repositorio.AgregarAsync(producto);

            Limpiar();
            await CargarProductosAsync();

            await Shell.Current.DisplayAlertAsync(
                "Aviso", "Producto registrado", "Aceptar");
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

    private async Task ActualizarAsync()
    {
        if (_ocupado)
            return;

        if (ProductoSeleccionado == null || !ValidarDatos())
        {
            await Shell.Current.DisplayAlertAsync(
                "Aviso", "Selecciona un producto y verifica los datos",
                "Aceptar");
            return;
        }

        _ocupado = true;

        try
        {
            var producto = new Producto
            {
                IdProducto = Utilidades.ObtenerId(ProductoSeleccionado),
                Nombre = Nombre.Trim(),
                Precio = decimal.Parse(Precio),
                Tipo = Tipo
            };

            await _repositorio.ActualizarAsync(producto);

            Limpiar();
            await CargarProductosAsync();

            await Shell.Current.DisplayAlertAsync(
                "Aviso", "Producto actualizado", "Aceptar");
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

    private async Task EliminarAsync()
    {
        if (_ocupado)
            return;

        if (ProductoSeleccionado == null)
        {
            await Shell.Current.DisplayAlertAsync(
                "Aviso", "Selecciona un producto", "Aceptar");
            return;
        }

        int id = Utilidades.ObtenerId(ProductoSeleccionado);

        _ocupado = true;

        try
        {
            bool confirmar = await Shell.Current.DisplayAlertAsync(
                "Eliminar",
                "¿Deseas eliminar el producto?",
                "Si",
                "No");

            if (!confirmar)
                return;

            await _repositorio.EliminarAsync(id);

            Limpiar();
            await CargarProductosAsync();
        }
        catch (DbUpdateException)
        {
            await Shell.Current.DisplayAlertAsync(
                "Aviso",
                "No se pudo eliminar el producto. Verifica si pertenece a un pedido.",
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
        ProductoSeleccionado = null;
        Nombre = string.Empty;
        Precio = string.Empty;
        Tipo = "Pizza";
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged(
        [CallerMemberName] string? propiedad = null)
    {
        PropertyChanged?.Invoke(
            this, new PropertyChangedEventArgs(propiedad));
    }
}