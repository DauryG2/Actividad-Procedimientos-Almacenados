using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Actividad_VII
{
    internal class Actualizar
    {
        public Actualizar(int id, string prod, string stock, string price)
        {
            if (id <= 0)
            {
                MessageBox.Show("Por favor, ingrese un ID válido.");
                return;
            }

            var connString = "Host=localhost;Username=postgres;Password=123456;Database=Pruebas";
            using var conn = new NpgsqlConnection(connString);

            conn.Open();

            using var cmd = new NpgsqlCommand("CALL act_prod(@p_id, @prod, @stock, @price);", conn);
            cmd.Parameters.AddWithValue("@p_id", id);
            cmd.Parameters.AddWithValue("@prod", string.IsNullOrWhiteSpace(prod) ? DBNull.Value : prod);
            cmd.Parameters.AddWithValue("@stock", string.IsNullOrWhiteSpace(stock) ? DBNull.Value : int.Parse(stock));
            cmd.Parameters.AddWithValue("@price", string.IsNullOrWhiteSpace(price) ? DBNull.Value : decimal.Parse(price));

            cmd.ExecuteNonQuery();

            MessageBox.Show("Actualizado correctamente.");
            conn.Close();
        }
    }
}

internal class Insertar
{
    public Insertar(string id, string prod, string stock, string price)
    {
        if (prod == "" || stock == "" || price == "")
        {
            MessageBox.Show("Por favor, complete todos los campos.");
            return;
        }

        var connString = "Host=localhost;Username=postgres;Password=123456;Database=Pruebas";
        using var conn = new NpgsqlConnection(connString);

        conn.Open();

        using var cmd = new NpgsqlCommand("CALL insert_prod(@prod, @stock, @price)", conn);
        cmd.Parameters.AddWithValue("@prod", prod);
        cmd.Parameters.AddWithValue("@stock", int.Parse(stock));
        cmd.Parameters.AddWithValue("@price", decimal.Parse(price));

        cmd.ExecuteNonQuery();

        MessageBox.Show("Producto insertado correctamente.");
        conn.Close();
    }
}
internal class Mostrar
{
    private DataGridView _dataGridView;

    public Mostrar(DataGridView dataGridView)
    {
        _dataGridView = dataGridView;

        var connString = "Host=localhost;Username=postgres;Password=123456;Database=Pruebas";
        using var conn = new NpgsqlConnection(connString);

        conn.Open();

        using var cmd = new NpgsqlCommand("SELECT id, prod_name AS \"Producto\", stock AS \"Stock\", price_prod AS \"Precio\" FROM productos ORDER BY id ASC;", conn);

        using var da = new NpgsqlDataAdapter(cmd);
        var dt = new DataTable();
        da.Fill(dt);
        _dataGridView.DataSource = dt;
        conn.Close();
    }
}

