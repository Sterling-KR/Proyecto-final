using System;
using System.Collections.Generic;
using System.Text;

namespace FiaoInteligente
{
  
    public class CreditoService
    {
        private int siguienteID = 1;

        public Credito CrearCredito(Cliente cliente,
                                    decimal monto,
                                    DateTime vencimiento)
        {
            if (!cliente.Estado)
                throw new InvalidOperationException(
                    "El cliente esta inactivo.");

            if (monto <= 0)
                throw new ArgumentException(
                    "El monto debe ser mayor que cero.");

            if (monto > cliente.CalcularCreditoDisponible())
                throw new InvalidOperationException(
                    "El cliente supera su limite de credito.");

            Credito nuevoCredito = new Credito(
                siguienteID,
                cliente.IdCliente,
                monto,
                vencimiento
            );

            cliente.AgregarCredito(nuevoCredito);

            siguienteID++;

            return nuevoCredito;
        }
    }
}
