CREATE TABLE EstadosTickets
(
IdEstadosTickets int identity (1,1) primary key,
TipoEstado varchar(20) not null
);

insert into EstadosTickets (TipoEstado) values
('Nuevo'),
('En proceso'), ('Resuelto'), ('Cerrado');