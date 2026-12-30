CREATE TABLE cartera.dbo.Cliente (
	id int IDENTITY(1,1) NOT NULL,
	Identificacion int NOT NULL,
	nombre varchar(100) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	correo varchar(100) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	CONSTRAINT Cliente_PK PRIMARY KEY (id),
	CONSTRAINT Cliente_UNIQUE UNIQUE (Identificacion),
	CONSTRAINT Cliente_UNIQUE_1 UNIQUE (correo)
);                                                                                                                                                                                CREATE TABLE cartera.dbo.Factura (
	id int IDENTITY(1,1) NOT NULL,
	ClienteId int NOT NULL,
	numero int NOT NULL,
	emision date NOT NULL,
	vencimiento date NOT NULL,
	importe numeric(38,0) NOT NULL,
	CONSTRAINT Factura_PK PRIMARY KEY (id),
	CONSTRAINT Factura_UNIQUE UNIQUE (numero),
	CONSTRAINT Factura_Cliente_FK FOREIGN KEY (ClienteId) REFERENCES cartera.dbo.Cliente(id)
);    
consultas   
"SELECT id, Identificacion, nombre, correo FROM cartera.dbo.Cliente;"

"SELECT id, Identificacion, nombre, correo FROM cartera.dbo.Cliente WHERE id = @Id;";

"INSERT INTO cartera.dbo.Cliente (Identificacion, nombre, correo) VALUES (@Identificacion, @Nombre, @Email); SELECT CAST(SCOPE_IDENTITY() as int);";

"UPDATE cartera.dbo.Cliente SET Identificacion = @Identificacion, nombre = @Nombre, correo = @Email WHERE id = @Id;";

"DELETE FROM cartera.dbo.Cliente WHERE id = @Id;";
