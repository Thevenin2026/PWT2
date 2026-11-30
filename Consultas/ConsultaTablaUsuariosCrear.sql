CREATE TABLE Usuarios
(
IdUsuario int identity(1,1) primary key,
Nombre varchar(100) not null,
Usuario varchar(50) not null,
CorreoElectronico varchar(100) not null,
Clave varchar(50) not null,
IdRol int not null,

constraint FK_Usuarios_Roles
FOREIGN KEY (IdRol)
references Roles(IdRol)
);