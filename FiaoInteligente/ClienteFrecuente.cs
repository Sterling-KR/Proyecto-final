using System;
using System.Collections.Generic;
using System.Text;

namespace FiaoInteligente
{
    public class ClienteFrecuente : Cliente
    {
        public ClienteFrecuente(int idcliente, string nombre, string telefono, string direccion)
            : base(idcliente, nombre, telefono, direccion)
        {
        }

        public override decimal CalcularLimiteCredito()
        {
            return 5000;
        }
    }
}
