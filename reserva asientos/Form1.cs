using System;
using System.Text;
using System.Windows.Forms;

namespace ReservaAsientos
{
    public partial class Form1 : Form
    {
        // false = Libre, true = Ocupado
        private bool[,] sala = new bool[3, 4];

        public Form1()
        {
            InitializeComponent();
        }

        private void BtnReservar_Click(object sender, EventArgs e)
        {
            int fila = cmbFila.SelectedIndex;
            int asiento = cmbAsiento.SelectedIndex;

            if (fila < 0 || asiento < 0)
            {
                MessageBox.Show("Seleccione la fila y el asiento.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (sala[fila, asiento])
            {
                MessageBox.Show("El asiento ya está ocupado.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            sala[fila, asiento] = true;
            MessageBox.Show("Asiento Reservado", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnMostrarMapa_Click(object sender, EventArgs e)
        {
            var sb = new StringBuilder();

            for (int i = 0; i < sala.GetLength(0); i++)
            {
                for (int j = 0; j < sala.GetLength(1); j++)
                {
                    if (sala[i, j])
                        sb.Append("[ OCUPADO ] ");
                    else
                        sb.Append("[ Libre ] ");
                }
                sb.AppendLine();
            }

            txtMapa.Text = sb.ToString();
        }

        private void txtMapa_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void lblMapa_Click(object sender, EventArgs e)
        {

        }

        private void cmbFila_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}