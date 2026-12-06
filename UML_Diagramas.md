# Artefactos UML ("As Built") - El Fiao Inteligente

## 1. Diagrama de Clases (Mermaid)

```mermaid
classDiagram
    class Cliente {
        <<abstract>>
        +int idcliente
        +string nombre
        +string telefono
        +string direccion
        +bool estado
        +string TipoCliente*
        +CalcularLimiteCredito()* decimal
        +ObtenerDiasPlazoCredito() int
        +CalcularDeudaTotal() decimal
        +CalcularCreditoDisponible() decimal
        +TieneCreditoVencido() bool
        +PuedeFiar(decimal monto) bool
        +AgregarCredito(Credito) void
    }

    class ClienteRegular {
        +string TipoCliente
        +CalcularLimiteCredito() decimal
        +ObtenerDiasPlazoCredito() int
    }

    class ClienteFrecuente {
        +string TipoCliente
        +CalcularLimiteCredito() decimal
        +ObtenerDiasPlazoCredito() int
    }

    class ClienteVIP {
        +string TipoCliente
        +CalcularLimiteCredito() decimal
        +ObtenerDiasPlazoCredito() int
    }

    class Credito {
        +int idcredito
        +int Idcliente
        +DateTime fecha
        +decimal montooriginal
        +decimal saldopendiente
        +DateTime fechavencimiento
        +EstadodeCredito estado
        +RegistrarAbono(int, decimal, string) Abono
        +EstaVencido() bool
        +EstaPagado() bool
    }

    class Abono {
        +int IdAbono
        +int IdCredito
        +DateTime Fecha
        +decimal Monto
        +string MetodoPago
    }

    class Venta {
        +int idventa
        +DateTime fecha
        +decimal total
        +bool escredito
        +int? idcliente
        +int? idcredito
    }

    class DetalleVenta {
        +int IdDetalle
        +int IdVenta
        +int IdProducto
        +int Cantidad
        +decimal PrecioUnitario
        +decimal Subtotal
    }

    class Inventario {
        +int idproducto
        +string nombre
        +string categoria
        +decimal preciounitario
        +int stockactual
        +int stockminimo
        +bool activo
        +RequiereReposicion() bool
        +ReponerStock(int) void
        +DescontarStock(int) void
    }

    class EstadodeCredito {
        <<enumeration>>
        pendiente
        pagado
        vencido
    }

    Cliente <|-- ClienteRegular
    Cliente <|-- ClienteFrecuente
    Cliente <|-- ClienteVIP
    Cliente "1" *-- "0..*" Credito : posee
    Credito "1" *-- "0..*" Abono : recibe
    Credito --> EstadodeCredito
    Cliente "1" -- "0..*" Venta : realiza
    Credito "0..1" -- "0..*" Venta : respalda
    Venta "1" *-- "1..*" DetalleVenta : contiene
    Inventario "1" -- "0..*" DetalleVenta : referenciado en
```

## 2. Diagrama de Casos de Uso

```mermaid
flowchart LR
    Admin((Dueño / Dependiente del Colmado))
    Admin --> UC1[Gestionar Clientes y Clasificación]
    Admin --> UC2[Gestionar Inventario y Reposición]
    Admin --> UC3[Registrar Venta al Contado]
    Admin --> UC4[Registrar Venta Fiada / Crédito]
    Admin --> UC5[Registrar Abonos a Créditos]
    Admin --> UC6[Consultar Reporte Financiero y Alertas]
    UC4 -.->|include| UC7[Validar Límite y Mora Vencida]
    UC3 -.->|include| UC8[Descontar Stock de Inventario]
    UC4 -.->|include| UC8
```
