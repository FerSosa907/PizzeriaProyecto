using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using PizzeriaProyecto.Interfaces;
using PizzeriaProyecto.Models;

namespace PizzeriaProyecto.ViewModels;

public class PedidosViewModel : INotifyPropertyChanged
{
    private readonly IRepositorio<Pedido> _repositorio;
    private readonly IPreparacionService _servicio;

    private readonly Dictionary<int, CancellationTokenSource>
        _cancelaciones = new();

    private bool _cargando;

    public ObservableCollection<PedidoActivo> Pedidos { get; set; }
        = new();

    public int PedidosEnPreparacion
    {
        get => _servicio.PedidosEnPreparacion;
    }

    public ICommand IniciarCommand { get; }
    public ICommand CancelarCommand { get; }
    public ICommand EntregarCommand { get; }
    public ICommand ActualizarCommand { get; }

    public PedidosViewModel(
        IRepositorio<Pedido> repositorio,
        IPreparacionService servicio)
    {
        _repositorio = repositorio;
        _servicio = servicio;

        IniciarCommand = new Command<PedidoActivo>(
            async pedido => await IniciarAsync(pedido));

        CancelarCommand = new Command<PedidoActivo>(
            async pedido => await CancelarAsync(pedido));

        EntregarCommand = new Command<PedidoActivo>(
            async pedido => await EntregarAsync(pedido));

        ActualizarCommand = new Command(
            async () => await CargarPedidosAsync());
    }

    public async Task CargarPedidosAsync()
    {
        if (_cargando)
            return;

        _cargando = true;

        try
        {
            var lista = await _repositorio.ObtenerTodosAsync();

            foreach (var pedido in lista)
            {
                if (pedido.Estado == "Entregado" ||
                    pedido.Estado == "Cancelado")
                    continue;

                var existente = Pedidos.FirstOrDefault(
                    p => p.IdPedido == pedido.IdPedido);

                if (existente != null)
                {
                    if (!existente.Ocupado &&
                        !_cancelaciones.ContainsKey(pedido.IdPedido) &&
                        existente.Estado == "En preparacion")
                    {
                        await CambiarEstadoAsync(existente, "Pendiente");
                        existente.Progreso = 0;
                    }

                    continue;
                }

                // Recuperar pedidos si la aplicacion se cerro
                // durante la preparacion.
                if (pedido.Estado == "En preparacion")
                {
                    pedido.Estado = "Pendiente";

                    await _repositorio.ActualizarAsync(pedido);
                }

                Pedidos.Add(new PedidoActivo(pedido));
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync(
                "Error", ex.Message, "Aceptar");
        }
        finally
        {
            _cargando = false;
        }
    }

    private async Task IniciarAsync(PedidoActivo pedido)
    {
        if (pedido == null || !pedido.PuedeIniciar)
            return;

        pedido.Ocupado = true;

        var cts = new CancellationTokenSource();

        _cancelaciones.Add(pedido.IdPedido, cts);

        try
        {
            pedido.Progreso = 0;

            await CambiarEstadoAsync(pedido, "En preparacion");

            var progreso = new Progress<int>(porcentaje =>
            {
                MainThread.BeginInvokeOnMainThread(() =>
                {
                    if (pedido.Estado == "En preparacion" &&
                        !cts.IsCancellationRequested)
                    {
                        pedido.Progreso = porcentaje / 100.0;
                    }
                });
            });

            pedido.Ocupado = false;

            var tarea = _servicio.PrepararPedidoAsync(
                progreso, cts.Token);

            OnPropertyChanged(nameof(PedidosEnPreparacion));

            try
            {
                await tarea;

                cts.Token.ThrowIfCancellationRequested();

                pedido.Ocupado = true;

                await CambiarEstadoAsync(pedido, "Listo");

                pedido.Progreso = 1;
            }
            catch (OperationCanceledException)
            {
                pedido.Ocupado = true;

                await CambiarEstadoAsync(pedido, "Cancelado");

                Pedidos.Remove(pedido);
            }
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync(
                "Error", ex.Message, "Aceptar");
        }
        finally
        {
            _cancelaciones.Remove(pedido.IdPedido);

            cts.Dispose();

            pedido.Ocupado = false;

            await MainThread.InvokeOnMainThreadAsync(() =>
            {
                OnPropertyChanged(nameof(PedidosEnPreparacion));
            });
        }
    }

    private async Task CancelarAsync(PedidoActivo pedido)
    {
        if (pedido == null || !pedido.PuedeCancelar)
            return;

        if (pedido.Estado == "En preparacion")
        {
            if (_cancelaciones.TryGetValue(
                pedido.IdPedido, out var cts))
            {
                pedido.Ocupado = true;

                cts.Cancel();
            }

            return;
        }

        pedido.Ocupado = true;

        try
        {
            await CambiarEstadoAsync(pedido, "Cancelado");

            Pedidos.Remove(pedido);
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync(
                "Error", ex.Message, "Aceptar");
        }
        finally
        {
            pedido.Ocupado = false;
        }
    }

    private async Task EntregarAsync(PedidoActivo pedido)
    {
        if (pedido == null || !pedido.PuedeEntregar)
            return;

        pedido.Ocupado = true;

        try
        {
            await CambiarEstadoAsync(pedido, "Entregado");

            Pedidos.Remove(pedido);
        }
        catch (Exception ex)
        {
            await Shell.Current.DisplayAlertAsync(
                "Error", ex.Message, "Aceptar");
        }
        finally
        {
            pedido.Ocupado = false;
        }
    }

    private async Task CambiarEstadoAsync(
        PedidoActivo pedido, string estado)
    {
        string estadoAnterior = pedido.Estado;

        pedido.Datos.Estado = estado;

        try
        {
            await _repositorio.ActualizarAsync(pedido.Datos);
        }
        catch
        {
            pedido.Datos.Estado = estadoAnterior;
            throw;
        }

        pedido.ActualizarEstado();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged(
        [CallerMemberName] string? propiedad = null)
    {
        PropertyChanged?.Invoke(
            this, new PropertyChangedEventArgs(propiedad));
    }

    public class PedidoActivo : INotifyPropertyChanged
    {
        private double _progreso;
        private bool _ocupado;

        public Pedido Datos { get; }

        public int IdPedido => Datos.IdPedido;

        public string NombreCliente => Datos.NombreCliente;

        public decimal Total => Datos.Total;

        public string Estado => Datos.Estado;

        public double Progreso
        {
            get => _progreso;
            set
            {
                _progreso = value;

                OnPropertyChanged();
                OnPropertyChanged(nameof(Porcentaje));
            }
        }

        public string Porcentaje
        {
            get => $"{Progreso * 100:0}%";
        }

        public bool Ocupado
        {
            get => _ocupado;
            set
            {
                _ocupado = value;

                ActualizarEstado();
            }
        }

        public bool PuedeIniciar =>
            !Ocupado && Estado == "Pendiente";

        public bool PuedeCancelar =>
            !Ocupado &&
            (Estado == "Pendiente" ||
             Estado == "En preparacion");

        public bool PuedeEntregar =>
            !Ocupado && Estado == "Listo";

        public PedidoActivo(Pedido pedido)
        {
            Datos = pedido;

            Progreso = pedido.Estado == "Listo" ? 1 : 0;
        }

        public void ActualizarEstado()
        {
            OnPropertyChanged(nameof(Estado));
            OnPropertyChanged(nameof(Ocupado));
            OnPropertyChanged(nameof(PuedeIniciar));
            OnPropertyChanged(nameof(PuedeCancelar));
            OnPropertyChanged(nameof(PuedeEntregar));
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(
            [CallerMemberName] string? propiedad = null)
        {
            PropertyChanged?.Invoke(
                this, new PropertyChangedEventArgs(propiedad));
        }
    }
}
