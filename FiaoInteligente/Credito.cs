using System;
using System.Collections.Generic;
using System.Text;

namespace FiaoInteligente
{
    public class Credito
    {
        public int idcredito {  get; private set; }
        public int Idcliente { get; private set; }
        public DateTime fecha { get; private set; }
        public decimal montooriginal { get; private set; }
        public decimal saldopendiente { get; private set; }
        public DateTime fechavencimiento { get; private set; }

        public EstadodeCredito estado
        {
            get
            {
                if (saldopendiente == 0)
                return EstadodeCredito.pagado;

                if (DateTime.Today > fechavencimiento.Date)
                    return EstadodeCredito.vencido;

                return EstadodeCredito.pendiente;
            }


        }

     

    }

}
