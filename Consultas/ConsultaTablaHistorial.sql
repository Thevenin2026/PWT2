CREATE TABLE HistorialTickets
(
    IdHistorial INT IDENTITY(1,1) PRIMARY KEY,
    IdTicket INT NOT NULL,
    IdUsuario INT NOT NULL,
    Fecha DATETIME NOT NULL,
    Comentario VARCHAR(1000) NOT NULL,

    CONSTRAINT FK_Historial_Ticket
        FOREIGN KEY(IdTicket)
        REFERENCES Tickets(IdTicket),

    CONSTRAINT FK_Historial_Usuario
        FOREIGN KEY(IdUsuario)
        REFERENCES Usuarios(IdUsuario)
);