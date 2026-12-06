# El Fiao Inteligente - Sistema de Gestión para Colmado (INF512)

Aplicación de consola orientada a objetos desarrollada en **C# (.NET 10)** con persistencia relacional en **SQLite (`Microsoft.Data.Sqlite`)** para gestionar inventario, ventas al contado y a crédito (*fiao*), límites de deuda polimórficos y control de vencimientos en un colmado dominicano.

## Arquitectura y Clases del Dominio (9 Clases de Dominio + Servicio y Repositorio)

1. **`Cliente` (Clase Abstracta):** Define la identidad, contacto, estado activo/inactivo, cálculo de deuda total, saldo disponible y reglas de aprobación de fiao (`PuedeFiar`, `TieneCreditoVencido`).
2. **`ClienteRegular`:** Subclase con límite de crédito de **RD$2,000** y plazo de **15 días**.
3. **`ClienteFrecuente`:** Subclase con límite de crédito de **RD$5,000** y plazo de **21 días**.
4. **`ClienteVIP`:** Subclase con límite de crédito de **RD$10,000** y plazo de **30 días**.
5. **`Inventario`:** Representa cada producto del colmado, controlando precio unitario, stock actual, stock mínimo, alertas de reposición (`RequiereReposicion()`) y descuento seguro de inventario (`DescontarStock()`).
6. **`Venta`:** Representa la transacción comercial (al contado o a crédito), compuesta por múltiples líneas (`DetalleVenta`), validando stock, estado del cliente, mora y límite de crédito antes de confirmar la operación.
7. **`DetalleVenta`:** Entidad de composición que registra cada producto, cantidad y precio histórico vendido dentro de una `Venta`.
8. **`Credito`:** Modela la cuenta por cobrar asociada a un cliente, calculando dinámicamente su estado (`pendiente`, `pagado`, `vencido`) y gestionando cargos y abonos.
9. **`Abono`:** Registra cada pago parcial o total aplicado a un `Credito`, incluyendo fecha y método de pago.
10. **`ResumenColmado`:** Modelo de agregación para el reporte financiero y operativo del colmado.
11. **`ColmadoService` y `CreditoService`:** Capa de lógica de negocio que coordina las operaciones transaccionales entre clientes, inventario, ventas, créditos y abonos.
12. **`SqliteRepositorio`:** Capa de persistencia relacional en 3FN con claves primarias, claves foráneas (`PRAGMA foreign_keys = ON`) y transacciones atómicas.

## Reglas de Negocio Implementadas

1. **Cálculo relevante:** Cálculo polimórfico del límite de crédito (`CalcularLimiteCredito()`), deuda total acumulada (`CalcularDeudaTotal()`) y crédito disponible (`CalcularCreditoDisponible()`).
2. **Regla basada en estado:** Un `Credito` pasa automáticamente a `EstadodeCredito.vencido` si `DateTime.Today > fechavencimiento` y `saldopendiente > 0`. Si un cliente tiene al menos un crédito vencido (`TieneCreditoVencido()`), el sistema bloquea cualquier nuevo fiao.
3. **Proceso multi-objeto:** `ColmadoService.RegistrarVenta()` coordina simultáneamente `Cliente`, `Inventario`, `Venta`, `DetalleVenta`, `Credito` y `SqliteRepositorio` dentro de una transacción.
4. **Restricciones de operación inválida:** Impide vender cantidades superiores al `stockactual`, fiar a clientes inactivos, fiar por encima del límite disponible o registrar abonos mayores al `saldopendiente`.

## Cómo Compilar y Ejecutar

```bash
cd FiaoInteligente
dotnet restore
dotnet run
```
Al iniciar por primera vez, se crea automáticamente la base de datos `fiao_inteligente.db` con datos ficticios de prueba.
