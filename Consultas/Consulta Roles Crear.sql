CREATE TABLE Roles
(
IdRol int identity (1,1) primary key,
Nombre varchar(50) not null
);
Go
insert into Roles (Nombre) values
('Administrador'),
('Trabajador'), ('Cliente');