using FiaoInteligente;
using System;

class Program
{
    static void Main()
    {
        Cliente cliente = new Cliente(
            1,
            "Juan Perez",
            "8095551234",
            "Santo Domingo",
            2000
        );

        CreditoService servicio = new CreditoService();

        try
        {
            Credito credito = servicio.CrearCredito(
                cliente,
                1200,
                DateTime.Today.AddDays(30)
            );

            Console.WriteLine("Credito registrado correctamente.");

            Console.WriteLine("Deuda: RD$" +
                cliente.CalcularDeudaTotal());

            Console.WriteLine("Disponible: RD$" +
                cliente.CalcularCreditoDisponible());

            credito.RegistrarAbono(400);

            Console.WriteLine("\nDespues del abono:");

            Console.WriteLine("Deuda: RD$" +
                cliente.CalcularDeudaTotal());

            Console.WriteLine("Disponible: RD$" +
                cliente.CalcularCreditoDisponible());
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}
