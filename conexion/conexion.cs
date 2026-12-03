using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using System.Data;
using Dapper;

public class Conexion
{
    private IDbConnection connection;

    public Conexion()
    {
        connection = new SqliteConnection($"Data Source = {Environment.CurrentDirectory}/data/bdd.db3;");
    }
    public async Task<IEnumerable<Cliente>> GetClientes()
    {
        var sql = @"SELECT * FROM CLIENTES";

        var clientes = await connection.QueryAsync<Cliente>(sql);

        return clientes;
    }

    //public List<Number> GetNums()
    public async Task<IEnumerable<Cliente>> GetCliente()
    {
        var sql = @"SELECT *
            FROM CLIENTES C
            INNER JOIN PROVEEDORES PVS ON PVS.id_proveedor = C.id_proveedor
            INNER JOIN PLANTAS PS ON PS.id_planta = PVS.id_planta;";

        var clientes = await connection.QueryAsync<Cliente, Proveedor, Planta, Cliente>(sql, (cliente, proveedor, planta) => {
        cliente.Proveedor = proveedor;
        cliente.Proveedor.Planta = planta;
        return cliente;
        } ,
        splitOn: "id_proveedor, id_planta" );

        return clientes;
    }
    public async Task<bool> InsertarCliente(Cliente cliente)
    {
        var sql = @"INSERT INTO Clientes (nombre, cedula, telefono, direccion, cantidad_planta) values (@nombre, @cedula, @telefono, @direccion, @cantidad_planta)";
        var row = await connection.ExecuteAsync(sql, cliente);
        if (row != 1) return false;
        return true;
    }

    //actualizar
    public async Task<int> UpdateCliente(int cedula, Cliente cliente){
        string sql = @"UPDATE Clientes SET nombre = @nombre, cedula = @cedula, telefono=@telefono, telefono=@telefono, direccion = @direccion WHERE cedula = '"+cedula+"';";

        var empleados = await connection.ExecuteAsync(sql, cliente);
        return empleados;
    }
     //eliminar
    public async Task<int> DeleteCliente(string cedula){
        string sql = @"DELETE FROM Clientes WHERE cedula = '"+cedula+"';";

        var empleados = await connection.ExecuteAsync(sql);
        return empleados;
    }

}
