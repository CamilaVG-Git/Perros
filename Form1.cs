using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Perros
{
    public partial class frm_Perros : Form
    {
        private clsPerro Perro;
        public frm_Perros()
        {
            InitializeComponent();
        }

        private void btn_Crear_Click(object sender, EventArgs e)
        {
            string Nombre = txt_Nombre.Text;
            string Raza = txt_Raza.Text;

            Perro = new clsPerro(Nombre, Raza);

            lbl_Mensaje.Text = "Perro creado correctamente";
        }

        private void cmb_Acción_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Perro == null)
            {
                lbl_Mensaje.Text = "Primero crea un perro";
                return;
            }

            string Acción = cmb_Acción.SelectedItem.ToString();

            if (Acción == "Ladrar")
            {
                lbl_Mensaje.Text = Perro.Ladrar();
            }
            else if (Acción == "Correr")
            {
                lbl_Mensaje.Text = Perro.Correr();
            }
        }
    }
}
