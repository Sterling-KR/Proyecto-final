using System;
using System.Collections.Generic;
using System.Text;

namespace FiaoInteligente
{
    public class Cliente
    {
        private List<Credito> creditos = new List<Credito>();

        public int IdCliente { get; private set; }
        public string Nombre { get; private set; }
        public string Telefono { get; private set; }
        public string Direccion { get; private set; }
        public decimal LimitedeCredito { get; private set; }
        public bool Estado { get; private set; }

        public IReadOnlyList<Credito> Creditos => creditos.AsReadOnly();

        public Cliente(int id, string nombre, string telefono,
                       string direccion, decimal limiteCredito)
        {
            if (limiteCredito < 0)
                throw new ArgumentException("El limite no puede ser negativo.");

            IdCliente = id;
            Nombre = nombre;
            Telefono = telefono;
            Direccion = direccion;
            LimitedeCredito = limiteCredito;
            Estado = true;
        }

        public void ActualizarDatos(string nombre, string telefono,
                                    string direccion)
        {
            Nombre = nombre;
            Telefono = telefono;
            Direccion = direccion;
        }

        public void AgregarCredito(Credito credito)
        {
            if (credito.IdCliente != IdCliente)
                throw new InvalidOperationException("El credito no pertenece a este cliente.");

            creditos.Add(credito);
        }

        public decimal CalcularDeudaTotal()
        {
            return creditos.Sum(c => c.SaldoPendiente);
        }

        public decimal CalcularCreditoDisponible()
        {
            return Math.Max(0, LimitedeCredito - CalcularDeudaTotal());
        }

        public void Desactivar()
        {
            Estado = false;
        }
    }
}
