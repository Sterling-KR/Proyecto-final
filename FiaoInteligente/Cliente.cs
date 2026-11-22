using System;
using System.Collections.Generic;
using System.Text;

namespace FiaoInteligente
{
    public abstract class Cliente
    {
        public int idcliente { get; set; }
        public string nombre { get; set; }
        public string telefono { get; set; }
        public string direccion { get; set; }
        public bool estado { get; set; }

        // Un cliente puede tener varios créditos (fiaos)
        public List<Credito> creditos = new List<Credito>();

        public Cliente(int idcliente, string nombre, string telefono, string direccion)
        {
            this.idcliente = idcliente;
            this.nombre = nombre;
            this.telefono = telefono;
            this.direccion = direccion;
            this.estado = true;
        }

        // POLIMORFISMO: cada tipo de cliente define su propio límite
        public abstract decimal CalcularLimiteCredito();

        // Suma el saldo pendiente de todos sus créditos
        public decimal CalcularDeudaTotal()
        {
            decimal total = 0;

            foreach (Credito c in creditos)
            {
                total = total + c.saldopendiente;
            }

            return total;
        }

        // Saldo disponible = límite - deuda
        public decimal CalcularSaldoDisponible()
        {
            return CalcularLimiteCredito() - CalcularDeudaTotal();
        }

        // Regla basada en estado: un crédito vencido bloquea nuevos fiaos
        public bool TieneCreditoVencido()
        {
            foreach (Credito c in creditos)
            {
                if (c.estado == EstadodeCredito.vencido)
                {
                    return true;
                }
            }

            return false;
        }

        // Regla de negocio: no se fía si supera el saldo disponible
        public bool PuedeFiar(decimal monto)
        {
            if (estado == false)
            {
                return false;
            }

            if (monto <= 0)
            {
                return false;
            }

            if (TieneCreditoVencido())
            {
                return false;
            }

            return monto <= CalcularSaldoDisponible();
        }

        // Proceso con varios objetos: Cliente + Credito
        public void AgregarCredito(Credito credito)
        {
            if (!PuedeFiar(credito.montooriginal))
            {
                throw new Exception("No se puede fiar a " + nombre + ": supera el saldo disponible o tiene un crédito vencido.");
            }

            creditos.Add(credito);
        }
    }
}
