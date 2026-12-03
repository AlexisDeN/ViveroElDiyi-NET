/* CREATING TABLE's*/
CREATE TABLE "PLANTAS" (
	"id_planta"	INTEGER,
	"fecha_siembra"	DATE NOT NULL,
	"tipo_planta"	TEXT NOT NULL,
	"color_planta"	TEXT NOT NULL,
	"descripcion"	TEXT NOT NULL,
	"cantidad"	INTEGER NOT NULL DEFAULT (1),
	PRIMARY KEY("id_planta" AUTOINCREMENT)
);

CREATE TABLE "PROVEEDORES" (
	"id_proveedor"	INTEGER,
	"nombre"	TEXT NOT NULL,
	"cedula"	TEXT NOT NULL,
	"nit"	TEXT NOT NULL,
	"telefono"	TEXT NOT NULL,
	"id_planta"	INTEGER NOT NULL,
	FOREIGN KEY("id_planta") REFERENCES "PLANTAS"("id_planta"),
	PRIMARY KEY("id_proveedor" AUTOINCREMENT)
);

CREATE TABLE "CLIENTES" (
	"id_cliente"	INTEGER,
	"nombre"	TEXT NOT NULL,
	"cedula"	TEXT NOT NULL,
	"telefono"	TEXT NOT NULL,
	"direccion"	TEXT NOT NULL,
	"cantidad_planta"	INTEGER NOT NULL DEFAULT 0,
	"id_proveedor"	INTEGER NOT NULL,
	FOREIGN KEY("id_proveedor") REFERENCES "PROVEEDORES"("id_proveedor"),
	PRIMARY KEY("id_cliente" AUTOINCREMENT)
);
/*INSERT DATA*/