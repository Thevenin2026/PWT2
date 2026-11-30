CREATE TABLE Prioridades
(
IdPrioridad int identity (1,1) primary key,
TipoPrioridad varchar(20) not null
);

insert into Prioridades (TipoPrioridad) values
('Baja'),
('Media'), ('Alta')