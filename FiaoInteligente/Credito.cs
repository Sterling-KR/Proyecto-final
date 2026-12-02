using System;
using System.Collections.Generic;
using System.Text;

namespace FiaoInteligente
{
    public class Credito
    {
        public int IdCredito { get; private set; }
        public int IdCliente { get; private set; }
        public DateTime Fecha { get; private set; }
        public decimal MontoOriginal { get; private set; }
        public decimal SaldoPendiente { get; private set; }
        public DateTime FechaVencimiento { get; private set; }

        public EstadodeCredito Estado
        {
            get
            {
                if (SaldoPendiente == 0)
                    return EstadodeCredito.pagado;

                if (DateTime.Today > FechaVencimiento.Date)
                    return EstadodeCredito.vencido;

                return EstadodeCredito.pendiente;
            }
        }

        public Credito(int idCredito, int idCliente,
                       decimal monto, DateTime vencimiento)
        {
            if (monto <= 0)
                throw new ArgumentException("El monto debe ser mayor que cero.");

            if (vencimiento.Date < DateTime.Today)
                throw new ArgumentException("La fecha de vencimiento no es válida.");

            IdCredito = idCredito;
            IdCliente = idCliente;
            Fecha = DateTime.Now;
            MontoOriginal = monto;
            SaldoPendiente = monto;
            FechaVencimiento = vencimiento;
        }

        public void RegistrarAbono(decimal monto)
        {
            if (monto <= 0)
                throw new ArgumentException("El abono debe ser mayor que cero.");

            if (Estado == EstadodeCredito.pagado)
                throw new InvalidOperationException("Este crédito ya está pagado.");

            if (monto > SaldoPendiente)
                throw new InvalidOperationException("El abono supera la deuda pendiente.");

            SaldoPendiente -= monto;
        }

        public bool EstaVencido()
        {
            return Estado == EstadodeCredito.vencido;
        }

        public bool EstaPagado()
        {
            return Estado == EstadodeCredito.pagado;
        }
    }

}
