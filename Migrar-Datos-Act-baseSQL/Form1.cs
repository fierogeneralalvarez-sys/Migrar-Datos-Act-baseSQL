using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Migrar_Datos_Act_baseSQL
{
    public partial class Form1 : Form
    {
        // Instancia del gestor y tablas en memoria
        private GestorDatos gestor = new GestorDatos();
        private DataTable dtJson, dtXml, dtTxt, dtCsv;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {


            dtJson = gestor.CargarJSON("datos.json");
            dtXml = gestor.CargarXML("datos.xml");
            dtTxt = gestor.CargarDelimitado("datos.txt", '\t'); // Tabulaciones
            dtCsv = gestor.CargarDelimitado("datos.csv", ',');  // Comas

            // Asignar datos a los grids individuales
            dgvJson.DataSource = dtJson;
            dgvXml.DataSource = dtXml;
            dgvTxt.DataSource = dtTxt;
            dgvCsv.DataSource = dtCsv;

            // Mostrar todo junto en el grid combinado
            ActualizarGridCombinado();
        }

        private void ActualizarGridCombinado()
        {
            dgvCombinado.DataSource = gestor.CombinarDataTables(dtJson, dtXml, dtTxt, dtCsv);
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (dtJson != null)
            {
                // Ajusta los valores según las columnas de tu dataset
                gestor.AgregarRegistro(dtJson, new object[] { "ID", "Nombre", "Dato" });
                ActualizarGridCombinado();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvJson.CurrentRow != null)
            {
                gestor.EliminarRegistro(dtJson, dgvJson.CurrentRow.Index);
                ActualizarGridCombinado();
            }
        }

        private void btnAgregarJson_Click(object sender, EventArgs e)
        {
            gestor.CargarJSON("datos.json");
        }
    }
}
