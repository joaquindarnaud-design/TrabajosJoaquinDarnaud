using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tp4EntitiFramework
{
    public partial class FrmDatosCiudadano : Form
    {
        private int? ciudadanoId;

        public FrmDatosCiudadano(int? id = null)
        {
            InitializeComponent();
            ciudadanoId = id;

            // Configuración modo oscuro
            this.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            foreach (Control c in this.Controls)
                c.ForeColor = System.Drawing.Color.White;

            if (id != null)
                CargarDatos();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (ciudadanoId != null)
                ActualizarCiudadano();
            else
                AgregarCiudadano();
        }

        private void AgregarCiudadano()
        {
            using var db = new CiudadanoDbContext();

           
            db.Database.EnsureCreated();

            var nuevo = new Ciudadano
            {
                Nombre = txtNombre.Text.Trim(),
                FechaNacimiento = dtpNacimiento.Checked ? dtpNacimiento.Value : null
            };

            db.Ciudadanos.Add(nuevo);
            db.SaveChanges();
            this.Close();
        }

        private void ActualizarCiudadano()
        {
            using var db = new CiudadanoDbContext();
            var ciudadano = db.Ciudadanos.Find(ciudadanoId);
            if (ciudadano != null)
            {
                ciudadano.Nombre = txtNombre.Text.Trim();
                ciudadano.FechaNacimiento = dtpNacimiento.Value;
                db.SaveChanges();
            }
            this.Close();
        }

        private void CargarDatos()
        {
            using var db = new CiudadanoDbContext();
            var ciudadano = db.Ciudadanos.AsNoTracking().FirstOrDefault(c => c.Id == ciudadanoId);
            if (ciudadano == null) return;

            txtNombre.Text = ciudadano.Nombre ?? string.Empty;

            if (ciudadano.FechaNacimiento.HasValue)
            {
                dtpNacimiento.Value = ciudadano.FechaNacimiento.Value;
                dtpNacimiento.Checked = true;
            }
            else
            {
                dtpNacimiento.Value = DateTime.Today;
                dtpNacimiento.Checked = false;
            }
        }
    }
}
