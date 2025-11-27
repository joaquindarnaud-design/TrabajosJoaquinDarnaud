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
    public partial class FrmTablaCiudadanos : Form
    {
        private readonly CiudadanoDbContext dbContext = new();

        public FrmTablaCiudadanos()
        {
            InitializeComponent();

            // Modo oscuro
            this.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            foreach (Control c in this.Controls)
                c.ForeColor = System.Drawing.Color.White;
        }

        private async void FrmTablaCiudadanos_Load(object sender, EventArgs e)
        {
            using var db = new CiudadanoDbContext();
            var datos = await db.Ciudadanos
                .AsNoTracking()
                .OrderBy(c => c.Id)
                .ToListAsync();

            dgvCiudadanos.DataSource = datos;
            dgvCiudadanos.Columns["FechaNacimiento"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvCiudadanos.Columns["FechaNacimiento"].DefaultCellStyle.NullValue = "";
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            dbContext.Dispose();
            base.OnFormClosed(e);
        }

        #region HELPERS
        private void RefrescarTabla()
        {
            using var db = new CiudadanoDbContext();
            var datos = db.Ciudadanos
                .AsNoTracking()
                .OrderByDescending(c => c.Id)
                .ToList();
            dgvCiudadanos.DataSource = datos;
        }
        #endregion

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            FrmDatosCiudadano frm = new FrmDatosCiudadano();
            frm.ShowDialog();
            RefrescarTabla();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvCiudadanos.CurrentRow != null)
            {
                int id = (int)dgvCiudadanos.CurrentRow.Cells["Id"].Value;
                var ciudadano = dbContext.Ciudadanos.Find(id);
                if (ciudadano != null)
                {
                    FrmDatosCiudadano frm = new FrmDatosCiudadano(id);
                    frm.ShowDialog();
                    RefrescarTabla();
                }
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvCiudadanos.CurrentRow != null)
            {
                int id = (int)dgvCiudadanos.CurrentRow.Cells["Id"].Value;
                var ciudadano = dbContext.Ciudadanos.Find(id);
                if (ciudadano != null)
                {
                    var resultado = MessageBox.Show($"¿Desea eliminar a {ciudadano.Nombre}?", "Confirmar", MessageBoxButtons.YesNo);
                    if (resultado == DialogResult.Yes)
                    {
                        dbContext.Ciudadanos.Remove(ciudadano);
                        dbContext.SaveChanges();
                        RefrescarTabla();
                    }
                }
            }
        }

        private void btnRefrescar_Click(object sender, EventArgs e)
        {
            RefrescarTabla();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
