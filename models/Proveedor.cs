using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

public class Proveedor
{
    public int id_proveedor { get; set; }
    public string nombre { get; set; }
    public string cedula { get; set; }
    public string nit { get; set; }
    public string telefono { get; set; }

    public ICollection<Cliente> Clientes { get; set; }
    public Planta Planta { get; set; }

    public Proveedor(){
        
    }

    public Proveedor(int id_proveedor, string nombre, string cedula, string nit, string telefono)
    {
        this.id_proveedor = id_proveedor;
        this.nombre = nombre;
        this.cedula = cedula;
        this.nit = nit;
        this.telefono = telefono;
    }

    public Proveedor(int id_proveedor)
    {
        this.id_proveedor = id_proveedor;
    }

    public override string ToString()
    {
        return $"Proveedor #{id_proveedor}:\nNombre: {nombre}\nCedula: {cedula}\nNit: {nit}\nTelefono: {telefono}\nDatos Planta: {{\n{Planta}\n}}";
    }
}