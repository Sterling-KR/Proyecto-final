using System;
using System.Collections.Generic;
using System.Text;

namespace FiaoInteligente
{
    public class Venta
    {
        public int idventa { get; private set; }
        public DateTime fecha { get; private set; }
        public int idproducto { get; private set; }
        public int cantidad { get; private set; }
        public decimal preciounitario { get; private set; }
        public decimal total => preciounitario * cantidad;
        public bool escredito { get; private set; }
        public int? idcliente { get; private set; }
        public int? idcredito { get; private set; }

        public Venta(
            int idventa,
            DateTime fecha,
            Inventario producto,
            int cantidad,
            bool escredito,
            int? idcliente = null,
            Credito? credito = null,
            decimal? limitecreditoCliente = null,
            bool clienteActivo = true,
            Action<Credito, decimal>? registrarCargoEnCredito = null)
        {
            if (idventa <= 0)
                throw new ArgumentOutOfRangeException(nameof(idventa), "El id de la venta debe ser mayor que cero.");
            if (producto is null)
                throw new ArgumentNullException(nameof(producto));
            if (cantidad <= 0)
                throw new ArgumentOutOfRangeException(nameof(cantidad), "La cantidad de la venta debe ser mayor que cero.");
            if (cantidad > producto.stockactual)
                throw new InvalidOperationException(
                    $"No se puede registrar la venta: la cantidad ({cantidad}) supera el inventario disponible ({producto.stockactual}).");

            decimal montoTotal = producto.preciounitario * cantidad;

            if (escredito)
            {
                if (!idcliente.HasValue || idcliente.Value <= 0)
                    throw new ArgumentException("Una venta a crédito requiere un cliente válido.", nameof(idcliente));
                if (!clienteActivo)
                    throw new InvalidOperationException("El cliente está inactivo para operar a crédito.");
                if (credito is null)
                    throw new ArgumentNullException(nameof(credito), "Una venta a crédito requiere un crédito asociado.");
                if (credito.Idcliente != idcliente.Value)
                    throw new InvalidOperationException("El crédito indicado no pertenece al cliente de la venta.");
                if (credito.estado == EstadodeCredito.vencido)
                    throw new InvalidOperationException("No se puede cargar una venta a un crédito vencido.");
                if (limitecreditoCliente.HasValue && (credito.saldopendiente + montoTotal) > limitecreditoCliente.Value)
                    throw new InvalidOperationException("La venta excede el límite de crédito del cliente.");
            }

            producto.DescontarStock(cantidad);

            this.idventa = idventa;
            this.fecha = fecha;
            this.idproducto = producto.idproducto;
            this.cantidad = cantidad;
            this.preciounitario = producto.preciounitario;
            this.escredito = escredito;
            this.idcliente = idcliente;
            this.idcredito = credito?.idcredito;

            if (escredito && credito is not null)
            {
                registrarCargoEnCredito?.Invoke(credito, montoTotal);
            }
        }
    }
}
