CREATE DATABASE PizzeriaBD;
GO

USE PizzeriaBD;
GO

-- Tabla Producto
CREATE TABLE Producto (
    IdProducto INT IDENTITY(1,1) PRIMARY KEY,
    Nombre VARCHAR(100) NOT NULL,
    Precio DECIMAL(10,2) NOT NULL,
    Tipo VARCHAR(20) NOT NULL,

    CONSTRAINT CK_Producto_Precio
        CHECK (Precio > 0),

    CONSTRAINT CK_Producto_Tipo
        CHECK (Tipo IN ('Pizza', 'Bebida', 'Complemento'))
);
GO

-- Tabla Pedido
CREATE TABLE Pedido (
    IdPedido INT IDENTITY(1,1) PRIMARY KEY,
    NombreCliente VARCHAR(100) NOT NULL,
    FechaPedido DATETIME NOT NULL DEFAULT GETDATE(),
    Estado VARCHAR(20) NOT NULL DEFAULT 'Pendiente',
    Total DECIMAL(10,2) NOT NULL DEFAULT 0,

    CONSTRAINT CK_Pedido_Total
        CHECK (Total >= 0),

    CONSTRAINT CK_Pedido_Estado
        CHECK (Estado IN (
            'Pendiente',
            'En preparacion',
            'Listo',
            'Entregado',
            'Cancelado'
        ))
);
GO

-- Tabla Detallepedido
CREATE TABLE DetallePedido (
    IdDetallePedido INT IDENTITY(1,1) PRIMARY KEY,
    IdPedido INT NOT NULL,
    IdProducto INT NOT NULL,
    Cantidad INT NOT NULL,
    PrecioUnitario DECIMAL(10,2) NOT NULL,

    CONSTRAINT FK_DetallePedido_Pedido
        FOREIGN KEY (IdPedido)
        REFERENCES Pedido(IdPedido)
        ON DELETE CASCADE,

    CONSTRAINT FK_DetallePedido_Producto
        FOREIGN KEY (IdProducto)
        REFERENCES Producto(IdProducto),

    CONSTRAINT CK_DetallePedido_Cantidad
        CHECK (Cantidad > 0),

    CONSTRAINT CK_DetallePedido_Precio
        CHECK (PrecioUnitario > 0)
);
GO

-- Insertar productos de prueba
INSERT INTO Producto (Nombre, Precio, Tipo)
VALUES
    ('Pizza pepperoni', 150.00, 'Pizza'),
    ('Pizza bawaiana', 160.00, 'Pizza'),
    ('Pizza mexicana', 180.00, 'Pizza'),
    ('Pizza de queso', 130.00, 'Pizza'),
    ('Pizza especial', 200.00, 'Pizza'),

    ('Coca 600ml', 25.00, 'Bebida'),
    ('Sprite 600ml', 25.00, 'Bebida'),
    ('Agua 600ml', 15.00, 'Bebida'),

    ('Papas a la francesa', 55.00, 'Complemento'),
    ('Orden de alitas', 90.00, 'Complemento'),
    ('Pan de ajo', 45.00, 'Complemento');
GO

