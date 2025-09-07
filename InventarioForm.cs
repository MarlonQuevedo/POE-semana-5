using System;
using System.Windows.Forms;

namespace POE_semana_5
{
    public partial class InventarioForm : Form
    {
        public InventarioForm()
        {
            InicializarComponentes();
        }

        private void InicializarComponentes()
        {
            // TableLayoutPanel para organizar los controles
            var table = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                RowCount = 2,
                ColumnCount = 4,
                AutoSize = true,
                Padding = new Padding(10)
            };

            // Labels
            var lblArticulo = new Label { Text = "Artículo", Anchor = AnchorStyles.Right, AutoSize = true };
            var lblPrecio = new Label { Text = "Precio", Anchor = AnchorStyles.Right, AutoSize = true };
            var lblStock = new Label { Text = "Stock", Anchor = AnchorStyles.Right, AutoSize = true };
            var lblCategoria = new Label { Text = "Categoría", Anchor = AnchorStyles.Right, AutoSize = true };

            // TextBoxes y ComboBox
            var txtArticulo = new TextBox { Anchor = AnchorStyles.Left, Width = 120 };
            var txtPrecio = new TextBox { Anchor = AnchorStyles.Left, Width = 120 };
            var txtStock = new TextBox { Anchor = AnchorStyles.Left, Width = 120 };
            var cmbCategoria = new ComboBox { Anchor = AnchorStyles.Left, Width = 120, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbCategoria.Items.AddRange(new string[] { "Electrónica", "Ropa", "Alimentos", "Hogar", "Otros" });
            cmbCategoria.SelectedIndex = 0;

            // Agregar controles al TableLayoutPanel
            table.Controls.Add(lblArticulo, 0, 0);
            table.Controls.Add(txtArticulo, 1, 0);
            table.Controls.Add(lblPrecio, 2, 0);
            table.Controls.Add(txtPrecio, 3, 0);
            table.Controls.Add(lblStock, 0, 1);
            table.Controls.Add(txtStock, 1, 1);
            table.Controls.Add(lblCategoria, 2, 1);
            table.Controls.Add(cmbCategoria, 3, 1);

            // Botón para agregar artículo
            var btnAgregar = new Button { Text = "Agregar Artículo", Dock = DockStyle.Top, Height = 30, Margin = new Padding(10) };

            // DataGridView para mostrar inventario
            var dgvInventario = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvInventario.Columns.Add("Articulo", "Artículo");
            dgvInventario.Columns.Add("Precio", "Precio");
            dgvInventario.Columns.Add("Stock", "Stock");
            dgvInventario.Columns.Add("Categoria", "Categoría");

            // Evento para agregar artículo
            btnAgregar.Click += (s, e) =>
            {
                if (!string.IsNullOrWhiteSpace(txtArticulo.Text) &&
                    !string.IsNullOrWhiteSpace(txtPrecio.Text) &&
                    !string.IsNullOrWhiteSpace(txtStock.Text))
                {
                    dgvInventario.Rows.Add(
                        txtArticulo.Text,
                        txtPrecio.Text,
                        txtStock.Text,
                        cmbCategoria.SelectedItem.ToString()
                    );
                    txtArticulo.Clear();
                    txtPrecio.Clear();
                    txtStock.Clear();
                    cmbCategoria.SelectedIndex = 0;
                }
                else
                {
                    MessageBox.Show("Por favor, complete todos los campos.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            // Agregar controles al formulario
            Controls.Add(dgvInventario);
            Controls.Add(btnAgregar);
            Controls.Add(table);

            // Estética general
            Text = "Sistema de Inventario";
            Width = 600;
            Height = 400;
            StartPosition = FormStartPosition.CenterScreen;
        }
    }
}
