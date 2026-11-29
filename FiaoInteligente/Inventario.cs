using System;
using System.Collections.Generic;
using System.Text;

namespace FiaoInteligente
{
    public class Inventario
    {
        public int idproducto { get; private set; }
        public string nombre { get; private set; }
        public decimal preciounitario { get; private set; }
        public int stockactual { get; private set; }
        public int stockminimo { get; private set; }
        public bool activo { get; private set; }

        public Inventario(int idproducto, string nombre, decimal preciounitario, int stockactual, int stockminimo = 5, bool activo = true)
        {
            if (idproducto <= 0)
                throw new ArgumentOutOfRangeException(nameof(idproducto), "El id del producto debe ser mayor que cero.");
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre del producto es obligatorio.", nameof(nombre));
            if (preciounitario <= 0)
                throw new ArgumentOutOfRangeException(nameof(preciounitario), "El precio unitario debe ser mayor que cero.");
            if (stockactual < 0)
                throw new ArgumentOutOfRangeException(nameof(stockactual), "El stock actual no puede ser negativo.");
            if (stockminimo < 0)
                throw new ArgumentOutOfRangeException(nameof(stockminimo), "El stock mínimo no puede ser negativo.");

            this.idproducto = idproducto;
            this.nombre = nombre.Trim();
            this.preciounitario = preciounitario;
            this.stockactual = stockactual;
            this.stockminimo = stockminimo;
            this.activo = activo;
        }

        public bool RequiereReposicion() => activo && stockactual <= stockminimo;

        public void ReponerStock(int cantidad)
        {
            if (cantidad <= 0)
                throw new ArgumentOutOfRangeException(nameof(cantidad), "La cantidad a reponer debe ser mayor que cero.");

            stockactual += cantidad;
        }

        public void Desactivar() => activo = false;

        public void Activar() => activo = true;

        internal void DescontarStock(int cantidad)
        {
            if (!activo)
                throw new InvalidOperationException($"El producto '{nombre}' está inactivo.");
            if (cantidad <= 0)
                throw new ArgumentOutOfRangeException(nameof(cantidad), "La cantidad debe ser mayor que cero.");
            if (cantidad > stockactual)
                throw new InvalidOperationException(
                    $"Stock insuficiente para '{nombre}'. Disponible: {stockactual}, solicitado: {cantidad}.");

            stockactual -= cantidad;
        }
    }
}
