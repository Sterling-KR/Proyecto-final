using System;
using FiaoInteligente;

// Datos ficticios
Cliente[] clientes = new Cliente[3];
clientes[0] = new ClienteRegular(1, "Juan", "809-000-0001", "Calle Duarte #1");
clientes[1] = new ClienteFrecuente(2, "María", "809-000-0002", "Calle Mella #2");
clientes[2] = new ClienteVIP(3, "Pedro", "809-000-0003", "Calle Sanchez #3");

// María ya debe 1,500 (crédito pendiente)
clientes[1].AgregarCredito(new Credito(1, 2, DateTime.Today, 1500, DateTime.Today.AddDays(15)));

// Pedro tiene un crédito de 500 que ya venció
clientes[2].AgregarCredito(new Credito(2, 3, DateTime.Today.AddDays(-40), 500, DateTime.Today.AddDays(-10)));

// POLIMORFISMO: el mismo código para los tres, cada uno responde a su manera
for (int i = 0; i < clientes.Length; i++)
{
    Console.WriteLine("Cliente: " + clientes[i].nombre);
    Console.WriteLine("Límite de crédito: " + clientes[i].CalcularLimiteCredito());
    Console.WriteLine("Deuda total: " + clientes[i].CalcularDeudaTotal());
    Console.WriteLine("Saldo disponible: " + clientes[i].CalcularSaldoDisponible());

    if (clientes[i].PuedeFiar(3000))
    {
        Console.WriteLine("Fiar 3000: APROBADO");
    }
    else
    {
        Console.WriteLine("Fiar 3000: RECHAZADO");
    }

    Console.WriteLine();
}
