using Npgsql;
using System.Data;
using System.Diagnostics;
using System.Xml;

namespace Actividad_VII
{
    public partial class PROCEDURE : Form
    {
        public PROCEDURE()
        {
            InitializeComponent();
            Size = new Size(610, 430);
            MinimumSize = new Size(610, 430);
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            Mostrar show = new Mostrar(dataGridView1);
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            Insertar insertar = new Insertar(IDBox.Text, Prod_Box.Text, Stock_Box.Text, Price_Box.Text);
            Mostrar show = new Mostrar(dataGridView1);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(IDBox.Text) && string.IsNullOrWhiteSpace(Prod_Box.Text) && string.IsNullOrWhiteSpace(Stock_Box.Text) && string.IsNullOrWhiteSpace(Price_Box.Text))
            {
                MessageBox.Show("Por favor, ingrese al menos un campo para actualizar.");
                return;
            }
            var actualizar = new Actualizar(int.Parse(IDBox.Text), Prod_Box.Text, Stock_Box.Text, Price_Box.Text);
            Mostrar show = new Mostrar(dataGridView1);
        }
    }
}
