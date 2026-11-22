using System;
using System.Collections.Generic;
using System.Text;

namespace FiaoInteligente
{
    public class ClienteVIP : Cliente
    {
        public ClienteVIP(int idcliente, string nombre, string telefono, string direccion)
            : base(idcliente, nombre, telefono, direccion)
        {
        }

        public override decimal CalcularLimiteCredito()
        {
            return 10000;
        }
    }
}
