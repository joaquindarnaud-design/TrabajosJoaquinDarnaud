namespace TP2
{
    public partial class form1 : Form
    {
        private readonly RepositorioPersonas _repo = new();

        public form1()
        {
            InitializeComponent();
            RefrescarGrilla();
        }

        private void RefrescarGrilla()
        {
            try
            {
                var list = _repo.ObtenerTodas();
                dgvPersonas.DataSource = list;
            }
            catch (AccesoDatosException ex)
            {
                MessageBox.Show(ex.Message, "Error BD", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                ValidarDatos();
                var p = new Persona
                {
                    Nombre = txtNombre.Text.Trim(),
                    Edad = int.Parse(txtEdad.Text.Trim()),
                    Telefono = txtTelefono.Text.Trim()
                };
                _repo.Agregar(p);
                RefrescarGrilla();
                LimpiarCampos();
                MessageBox.Show("Persona agregada.", "Ok", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (DatosIncompletosException ex) { MessageBox.Show(ex.Message, "Datos", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            catch (AccesoDatosException ex) { MessageBox.Show(ex.Message, "BD", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }



        private int? ObtenerIdSeleccionado()
        {
            try
            {
                if (dgvPersonas.CurrentRow == null) return null;
                var cell = dgvPersonas.CurrentRow.Cells["Id"];
                if (cell == null) return null;
                return Convert.ToInt32(cell.Value);
            }
            catch { return null; }
        }

        private void ValidarDatos()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
                throw new DatosIncompletosException("Debe ingresar un nombre.");
            if (!int.TryParse(txtEdad.Text.Trim(), out _))
                throw new DatosIncompletosException("La edad debe ser un número entero.");
        }

        private void LimpiarCampos()
        {
            txtNombre.Text = "";
            txtEdad.Text = "";
            txtTelefono.Text = "";
        }



        private void dgvPersonas_SelectionChanged(object sender, EventArgs e)
        {
            var id = ObtenerIdSeleccionado();
            btnEdit.Enabled = id != null;
            btnDelete.Enabled = id != null;

            if (id != null && dgvPersonas.CurrentRow != null)
            {
                txtNombre.Text = dgvPersonas.CurrentRow.Cells["Nombre"].Value?.ToString() ?? "";
                txtEdad.Text = dgvPersonas.CurrentRow.Cells["Edad"].Value?.ToString() ?? "";
                txtTelefono.Text = dgvPersonas.CurrentRow.Cells["Telefono"].Value?.ToString() ?? "";
            }
        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            var id = ObtenerIdSeleccionado();
            if (id == null) { MessageBox.Show("Seleccione una fila.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            try
            {
                ValidarDatos();
                var p = new Persona
                {
                    Id = id.Value,
                    Nombre = txtNombre.Text.Trim(),
                    Edad = int.Parse(txtEdad.Text.Trim()),
                    Telefono = txtTelefono.Text.Trim()
                };
                _repo.Actualizar(p);
                RefrescarGrilla();
                LimpiarCampos();
                MessageBox.Show("Persona actualizada.", "Ok", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (DatosIncompletosException ex) { MessageBox.Show(ex.Message, "Datos", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            catch (AccesoDatosException ex) { MessageBox.Show(ex.Message, "BD", MessageBoxButtons.OK, MessageBoxIcon.Error); }

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            var id = ObtenerIdSeleccionado();
            if (id == null) { MessageBox.Show("Seleccione una fila.", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            try
            {
                ValidarDatos();
                var p = new Persona
                {
                    Id = id.Value,
                    Nombre = txtNombre.Text.Trim(),
                    Edad = int.Parse(txtEdad.Text.Trim()),
                    Telefono = txtTelefono.Text.Trim()
                };
                _repo.Actualizar(p);
                RefrescarGrilla();
                LimpiarCampos();
                MessageBox.Show("Persona actualizada.", "Ok", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (DatosIncompletosException ex) { MessageBox.Show(ex.Message, "Datos", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
            catch (AccesoDatosException ex) { MessageBox.Show(ex.Message, "BD", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
    }
}
