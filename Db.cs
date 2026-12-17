using System.Data;
using Npgsql;
namespace TemplateResponsi;
public static class Db
{
    public static string ConnectionString =
        "Host=localhost;Port=5432;Username=postgres;Password=informatika;Database=responsi_db";
    public static DataTable Query(string sql, params NpgsqlParameter[] parameters)
    {
        using var conn = new NpgsqlConnection(ConnectionString);
        using var cmd = new NpgsqlCommand(sql, conn);
        if (parameters.Length > 0)
            cmd.Parameters.AddRange(parameters);

        using var adapter = new NpgsqlDataAdapter(cmd);
        var dt = new DataTable();
        adapter.Fill(dt);
        return dt;
    }
    public static int Exec(string sql, params NpgsqlParameter[] parameters)
    {
        using var conn = new NpgsqlConnection(ConnectionString);
        conn.Open();
        using var cmd = new NpgsqlCommand(sql, conn);
        if (parameters.Length > 0)
            cmd.Parameters.AddRange(parameters);

        var result = cmd.ExecuteScalar();
        return result is null or DBNull ? 0 : Convert.ToInt32(result);
    }
}
