# Matriz de Pruebas y Verificación - El Fiao Inteligente

| ID | Función / Regla | Datos iniciales | Acción | Resultado esperado | Resultado obtenido | Estado |
|---|---|---|---|---|---|---|
| T-01 | Polimorfismo de límite de crédito | Clientes Regular (Juan), Frecuente (María), VIP (Pedro) | Consultar `CalcularLimiteCredito()` | Regular: RD$2,000; Frecuente: RD$5,000; VIP: RD$10,000 | Valores exactos calculados por cada subclase | Aprobada |
| T-02 | Venta al contado válida | Arroz 10lb (Stock: 25, Precio: RD$350) | Registrar venta contado de 2 unidades | Total RD$700, stock baja a 23, guardado en SQLite | Venta registrada y stock actualizado en BD | Aprobada |
| T-03 | Restricción de stock insuficiente (Inválido) | Aceite Crisol (Stock: 15) | Intentar vender 20 unidades | Lanza `InvalidOperationException` y no altera stock | Excepción controlada; stock permanece en 15 | Aprobada |
| T-04 | Bloqueo por crédito vencido (Regla de estado) | Pedro VIP con crédito #2 vencido hace 5 días | Intentar registrar venta fiada de RD$350 | Rechaza operación por mora vencida activa | Operación denegada con mensaje claro de mora | Aprobada |
| T-05 | Validación de límite de crédito (Caso límite) | Juan Regular (Límite RD$2,000, Deuda RD$0) | Registrar venta fiada de exactamente RD$2,000 | Aprobada; saldo disponible queda en RD$0.00 | Crédito creado y saldo disponible = RD$0.00 | Aprobada |
| T-06 | Exceso de límite de crédito (Inválido) | Juan Regular (Disponible RD$0.00) | Intentar fiar RD$100 adicionales | Rechaza por superar el límite disponible | Excepción controlada; no crea deuda adicional | Aprobada |
| T-07 | Registro de abono y cambio de estado | Crédito pendiente de RD$1,500 | Registrar abono parcial de RD$500 y luego RD$1,000 | Saldo pasa a RD$1,000 y luego a RD$0 (`pagado`) | Abonos persistidos y estado actualizado a `pagado` | Aprobada |
| T-08 | Persistencia entre ejecuciones | Datos creados en sesión 1 | Cerrar aplicación y volver a ejecutar `dotnet run` | Clientes, inventario, ventas y abonos persisten en `fiao_inteligente.db` | Todos los registros recuperados íntegros | Aprobada |
