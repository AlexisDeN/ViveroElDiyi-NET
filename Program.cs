using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
class Program
{
    static async Task Main(string[] args)
    {
        Conexion conexion = new Conexion();
       int opcion = 0;
      do{
        Console.WriteLine("Ingrese ");
         opcion = int.Parse(Console.ReadLine());

        var con = await conexion.InsertarCliente(new Cliente("Juanito Perez", "12345", "123234234", "direccion ccc", 23));
        var clientes = await conexion.GetClientes();

        foreach(var cliente in clientes.ToList()){
            Console.WriteLine(cliente);
        }

      } while(opcion != 5);
    }
}    