using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

public class Cliente
{
    public int id_cliente { get; set; }
    public string nombre { get; set; }
    public string cedula { get; set; }
    public string telefono { get; set; }
    public string direccion { get; set; }
    public int cantidad_planta {get; set;}
    public Proveedor Proveedor { get; set; }

    public Cliente(string nombre, string cedula, string telefono, string direccion, int cantidad_planta){
        this.nombre = nombre;
        this.cedula = cedula;
        this.telefono = telefono;
        this.direccion = direccion;
        this.cantidad_planta = cantidad_planta;
    }

     public Cliente(string nombre, string cedula, string telefono, string direccion, int cantidad_planta, Proveedor proveedor){
        this.nombre = nombre;
        this.cedula = cedula;
        this.telefono = telefono;
        this.direccion = direccion;
        this.cantidad_planta = cantidad_planta;
        this.Proveedor = proveedor;
    }
    public Cliente(){
    }

    public override string ToString()
    {
        return $"Cliente #{id_cliente}:\nNombre: {nombre}\nCedula: {cedula}\nTelefono: {telefono}\nDirección: {direccion}\nCantidad Planta:{cantidad_planta}\nDatos Proveedor: \n\t{{\n{Proveedor}\n}}";
    }

}