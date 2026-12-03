using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

public class Planta
{
    public int id_planta { get; set; }
    public DateTime fecha_siembra { get; set; }
    public string tipo_planta { get; set; }
    public string color_planta { get; set; }
    public string descripcion { get; set; }
    
    public ICollection<Proveedor> Proveedores { get; set; }

    public override string ToString()
    {
        return $"Planta #{id_planta}:\nFecha Siembra: {fecha_siembra}\nTipo Planta: {tipo_planta}\nColor Planta: {color_planta}\nDescripcion: {descripcion}\n";
    }
}