
CREATE TABLE Tickets
(
IdTicket int identity(1,1) primary key,
Titulo varchar(200) not null,
Descripcion varchar(1000) not null,
IdPrioridad int not null,
IdEstadosTickets int not null,
Cliente int not null,
TrabajadorAtendiendo int null,
FechaDeCreacion date not null,

constraint FK_Tickets_Prioridades
FOREIGN KEY (IdPrioridad)
references Prioridades(IdPrioridad),

constraint FK_Tickets_EstadosTickets
FOREIGN KEY (IdEstadosTickets)
references EstadosTickets(IdEstadosTickets),

constraint FK_Tickets_Cliente
FOREIGN KEY (Cliente)
references Usuarios(IdUsuario),

constraint FK_Tickets_Trabajador
FOREIGN KEY (TrabajadorAtendiendo)
references Usuarios(IdUsuario)
);