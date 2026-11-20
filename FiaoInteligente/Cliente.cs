using System;
using System.Collections.Generic;
using System.Text;

namespace FiaoInteligente
{
    internal class Cliente
    {
        int idcliente { get; set; }
        string nombre { get; set; }
        string telefono { get; set; }
        string direccion { get; set; }
        decimal limitecredito { get; set; }
        bool estado { get; set; }
    }
}
