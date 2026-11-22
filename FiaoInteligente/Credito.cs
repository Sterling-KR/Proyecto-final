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

        // CONSTRUCTOR AGREGADO (único cambio): permite crear un crédito con sus datos
        public Credito(int idcredito, int idcliente, DateTime fecha, decimal montooriginal, DateTime fechavencimiento)
        {
            this.idcredito = idcredito;
            this.Idcliente = idcliente;
            this.fecha = fecha;
            this.montooriginal = montooriginal;
            this.saldopendiente = montooriginal;
            this.fechavencimiento = fechavencimiento;
        }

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
