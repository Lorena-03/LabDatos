namespace LabDatos
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblDirecta = new Label();
            lblIndexada = new Label();
            lblBytes = new Label();
            tabControl1 = new TabControl();
            tabDatos = new TabPage();
            label5 = new Label();
            btnLimpiar = new Button();
            btnCargarDatos = new Button();
            dgvDatos = new DataGridView();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnAgregar = new Button();
            btnBuscar = new Button();
            txtId = new TextBox();
            txtNombre = new TextBox();
            txtEdad = new TextBox();
            txtBuscar = new TextBox();
            tabPage2 = new TabPage();
            lblSecuencial = new Label();
            btnSecuencial = new Button();
            label6 = new Label();
            dgvIndexado = new DataGridView();
            lblDirecto = new Label();
            lblIndexado = new Label();
            btnIndexada = new Button();
            btnDirecta = new Button();
            txtBuscar2 = new TextBox();
            label4 = new Label();
            tabPage1 = new TabPage();
            label7 = new Label();
            lblPorcentaje = new Label();
            progressBar1 = new ProgressBar();
            btnSincronizar = new Button();
            btnMigrar = new Button();
            dgvCiudadanos = new DataGridView();
            btnVerSQL = new Button();
            btnCargar = new Button();
            tabControl1.SuspendLayout();
            tabDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvIndexado).BeginInit();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCiudadanos).BeginInit();
            SuspendLayout();
            // 
            // lblDirecta
            // 
            lblDirecta.Location = new Point(0, 0);
            lblDirecta.Name = "lblDirecta";
            lblDirecta.Size = new Size(100, 23);
            lblDirecta.TabIndex = 0;
            // 
            // lblIndexada
            // 
            lblIndexada.Location = new Point(0, 0);
            lblIndexada.Name = "lblIndexada";
            lblIndexada.Size = new Size(100, 23);
            lblIndexada.TabIndex = 0;
            // 
            // lblBytes
            // 
            lblBytes.Location = new Point(0, 0);
            lblBytes.Name = "lblBytes";
            lblBytes.Size = new Size(100, 23);
            lblBytes.TabIndex = 0;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabDatos);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(974, 579);
            tabControl1.TabIndex = 0;
            // 
            // tabDatos
            // 
            tabDatos.BackColor = Color.Gainsboro;
            tabDatos.Controls.Add(label5);
            tabDatos.Controls.Add(btnLimpiar);
            tabDatos.Controls.Add(btnCargarDatos);
            tabDatos.Controls.Add(dgvDatos);
            tabDatos.Controls.Add(label3);
            tabDatos.Controls.Add(label2);
            tabDatos.Controls.Add(label1);
            tabDatos.Controls.Add(btnAgregar);
            tabDatos.Controls.Add(btnBuscar);
            tabDatos.Controls.Add(txtId);
            tabDatos.Controls.Add(txtNombre);
            tabDatos.Controls.Add(txtEdad);
            tabDatos.Controls.Add(txtBuscar);
            tabDatos.Location = new Point(4, 34);
            tabDatos.Name = "tabDatos";
            tabDatos.Padding = new Padding(3);
            tabDatos.Size = new Size(966, 541);
            tabDatos.TabIndex = 0;
            tabDatos.Text = "Nivel1: Registro";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(319, 29);
            label5.Name = "label5";
            label5.Size = new Size(226, 30);
            label5.TabIndex = 12;
            label5.Text = "Registro Ciudadanos";
            // 
            // btnLimpiar
            // 
            btnLimpiar.BackColor = Color.Red;
            btnLimpiar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnLimpiar.ForeColor = Color.White;
            btnLimpiar.Location = new Point(798, 462);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(136, 45);
            btnLimpiar.TabIndex = 11;
            btnLimpiar.Text = "Limpiar🔄";
            btnLimpiar.UseVisualStyleBackColor = false;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnCargarDatos
            // 
            btnCargarDatos.BackColor = Color.DodgerBlue;
            btnCargarDatos.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCargarDatos.ForeColor = Color.White;
            btnCargarDatos.Location = new Point(771, 74);
            btnCargarDatos.Name = "btnCargarDatos";
            btnCargarDatos.Size = new Size(163, 47);
            btnCargarDatos.TabIndex = 10;
            btnCargarDatos.Text = "Cargar ⬆⬆";
            btnCargarDatos.UseVisualStyleBackColor = false;
            btnCargarDatos.Click += btnCargarDatos_Click;
            // 
            // dgvDatos
            // 
            dgvDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDatos.Location = new Point(307, 138);
            dgvDatos.Name = "dgvDatos";
            dgvDatos.RowHeadersWidth = 62;
            dgvDatos.Size = new Size(627, 308);
            dgvDatos.TabIndex = 9;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(31, 298);
            label3.Name = "label3";
            label3.Size = new Size(54, 25);
            label3.TabIndex = 8;
            label3.Text = "Edad";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(31, 219);
            label2.Name = "label2";
            label2.Size = new Size(81, 25);
            label2.TabIndex = 7;
            label2.Text = "Nombre";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(31, 138);
            label1.Name = "label1";
            label1.Size = new Size(29, 25);
            label1.TabIndex = 6;
            label1.Text = "Id";
            // 
            // btnAgregar
            // 
            btnAgregar.BackColor = Color.SteelBlue;
            btnAgregar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAgregar.ForeColor = Color.White;
            btnAgregar.Location = new Point(120, 374);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(163, 50);
            btnAgregar.TabIndex = 5;
            btnAgregar.Text = "Agregar 📤";
            btnAgregar.UseVisualStyleBackColor = false;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = Color.DarkGreen;
            btnBuscar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBuscar.ForeColor = Color.White;
            btnBuscar.Location = new Point(31, 462);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(139, 45);
            btnBuscar.TabIndex = 4;
            btnBuscar.Text = "Leer📄";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // txtId
            // 
            txtId.Location = new Point(120, 132);
            txtId.Name = "txtId";
            txtId.Size = new Size(150, 31);
            txtId.TabIndex = 3;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(120, 213);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(150, 31);
            txtNombre.TabIndex = 2;
            // 
            // txtEdad
            // 
            txtEdad.Location = new Point(120, 292);
            txtEdad.Name = "txtEdad";
            txtEdad.Size = new Size(150, 31);
            txtEdad.TabIndex = 1;
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(176, 469);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(114, 31);
            txtBuscar.TabIndex = 0;
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.Gainsboro;
            tabPage2.Controls.Add(lblSecuencial);
            tabPage2.Controls.Add(btnSecuencial);
            tabPage2.Controls.Add(label6);
            tabPage2.Controls.Add(dgvIndexado);
            tabPage2.Controls.Add(lblDirecto);
            tabPage2.Controls.Add(lblIndexado);
            tabPage2.Controls.Add(btnIndexada);
            tabPage2.Controls.Add(btnDirecta);
            tabPage2.Controls.Add(txtBuscar2);
            tabPage2.Controls.Add(label4);
            tabPage2.Location = new Point(4, 34);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(966, 541);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Nivel 2: Indexador";
            // 
            // lblSecuencial
            // 
            lblSecuencial.AutoSize = true;
            lblSecuencial.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSecuencial.ForeColor = Color.Red;
            lblSecuencial.Location = new Point(21, 376);
            lblSecuencial.Name = "lblSecuencial";
            lblSecuencial.Size = new Size(251, 25);
            lblSecuencial.TabIndex = 10;
            lblSecuencial.Text = "Tiempo Secuencial:               ";
            // 
            // btnSecuencial
            // 
            btnSecuencial.BackColor = Color.RoyalBlue;
            btnSecuencial.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSecuencial.ForeColor = Color.White;
            btnSecuencial.Location = new Point(386, 153);
            btnSecuencial.Name = "btnSecuencial";
            btnSecuencial.Size = new Size(132, 61);
            btnSecuencial.TabIndex = 9;
            btnSecuencial.Text = "Busqueda Secuencial";
            btnSecuencial.UseVisualStyleBackColor = false;
            btnSecuencial.Click += btnSecuencial_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(338, 25);
            label6.Name = "label6";
            label6.Size = new Size(254, 30);
            label6.TabIndex = 8;
            label6.Text = "Busqueda Comparativa";
            // 
            // dgvIndexado
            // 
            dgvIndexado.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvIndexado.Location = new Point(286, 237);
            dgvIndexado.Name = "dgvIndexado";
            dgvIndexado.RowHeadersWidth = 62;
            dgvIndexado.Size = new Size(591, 108);
            dgvIndexado.TabIndex = 7;
            // 
            // lblDirecto
            // 
            lblDirecto.AutoSize = true;
            lblDirecto.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDirecto.ForeColor = Color.Green;
            lblDirecto.Location = new Point(21, 259);
            lblDirecto.Name = "lblDirecto";
            lblDirecto.Size = new Size(223, 25);
            lblDirecto.TabIndex = 6;
            lblDirecto.Text = "Tiempo Directo:               ";
            // 
            // lblIndexado
            // 
            lblIndexado.AutoSize = true;
            lblIndexado.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblIndexado.ForeColor = Color.Blue;
            lblIndexado.Location = new Point(21, 320);
            lblIndexado.Name = "lblIndexado";
            lblIndexado.Size = new Size(241, 25);
            lblIndexado.TabIndex = 5;
            lblIndexado.Text = "Tiempo Indexado:               ";
            // 
            // btnIndexada
            // 
            btnIndexada.BackColor = Color.LightSeaGreen;
            btnIndexada.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnIndexada.ForeColor = Color.White;
            btnIndexada.Location = new Point(202, 153);
            btnIndexada.Name = "btnIndexada";
            btnIndexada.Size = new Size(132, 61);
            btnIndexada.TabIndex = 3;
            btnIndexada.Text = "Busqueda Indexada";
            btnIndexada.UseVisualStyleBackColor = false;
            btnIndexada.Click += btnIndexada_Click;
            // 
            // btnDirecta
            // 
            btnDirecta.BackColor = Color.SteelBlue;
            btnDirecta.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDirecta.ForeColor = Color.White;
            btnDirecta.Location = new Point(39, 153);
            btnDirecta.Name = "btnDirecta";
            btnDirecta.Size = new Size(125, 61);
            btnDirecta.TabIndex = 2;
            btnDirecta.Text = "Busqueda Directa";
            btnDirecta.UseVisualStyleBackColor = false;
            btnDirecta.Click += btnDirecta_Click;
            // 
            // txtBuscar2
            // 
            txtBuscar2.Location = new Point(202, 101);
            txtBuscar2.Name = "txtBuscar2";
            txtBuscar2.Size = new Size(150, 31);
            txtBuscar2.TabIndex = 1;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(39, 104);
            label4.Name = "label4";
            label4.Size = new Size(122, 25);
            label4.TabIndex = 0;
            label4.Text = "Busqueda🔍";
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(label7);
            tabPage1.Controls.Add(lblPorcentaje);
            tabPage1.Controls.Add(progressBar1);
            tabPage1.Controls.Add(btnSincronizar);
            tabPage1.Controls.Add(btnMigrar);
            tabPage1.Controls.Add(dgvCiudadanos);
            tabPage1.Controls.Add(btnVerSQL);
            tabPage1.Controls.Add(btnCargar);
            tabPage1.ForeColor = SystemColors.ControlText;
            tabPage1.Location = new Point(4, 34);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(966, 541);
            tabPage1.TabIndex = 2;
            tabPage1.Text = "Nivel 3: SQL";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(401, 15);
            label7.Name = "label7";
            label7.Size = new Size(148, 30);
            label7.TabIndex = 8;
            label7.Text = "Migrar a SQL";
            // 
            // lblPorcentaje
            // 
            lblPorcentaje.AutoSize = true;
            lblPorcentaje.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPorcentaje.ForeColor = Color.Black;
            lblPorcentaje.Location = new Point(117, 459);
            lblPorcentaje.Name = "lblPorcentaje";
            lblPorcentaje.Size = new Size(141, 25);
            lblPorcentaje.TabIndex = 7;
            lblPorcentaje.Text = "Migrando:   0%";
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(117, 499);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(663, 34);
            progressBar1.TabIndex = 6;
            // 
            // btnSincronizar
            // 
            btnSincronizar.BackColor = Color.SteelBlue;
            btnSincronizar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSincronizar.ForeColor = Color.White;
            btnSincronizar.Location = new Point(596, 95);
            btnSincronizar.Name = "btnSincronizar";
            btnSincronizar.Size = new Size(157, 45);
            btnSincronizar.TabIndex = 5;
            btnSincronizar.Text = "Sincronizar🔗";
            btnSincronizar.UseVisualStyleBackColor = false;
            btnSincronizar.Click += btnSincronizar_Click;
            // 
            // btnMigrar
            // 
            btnMigrar.BackColor = Color.DarkGreen;
            btnMigrar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnMigrar.ForeColor = Color.White;
            btnMigrar.Location = new Point(294, 95);
            btnMigrar.Name = "btnMigrar";
            btnMigrar.Size = new Size(112, 45);
            btnMigrar.TabIndex = 4;
            btnMigrar.Text = "Migrar🔁";
            btnMigrar.UseVisualStyleBackColor = false;
            btnMigrar.Click += btnMigrar_Click;
            // 
            // dgvCiudadanos
            // 
            dgvCiudadanos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCiudadanos.Location = new Point(117, 159);
            dgvCiudadanos.Name = "dgvCiudadanos";
            dgvCiudadanos.RowHeadersWidth = 62;
            dgvCiudadanos.Size = new Size(663, 279);
            dgvCiudadanos.TabIndex = 3;
            // 
            // btnVerSQL
            // 
            btnVerSQL.BackColor = Color.Red;
            btnVerSQL.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVerSQL.ForeColor = Color.White;
            btnVerSQL.Location = new Point(444, 95);
            btnVerSQL.Name = "btnVerSQL";
            btnVerSQL.Size = new Size(118, 45);
            btnVerSQL.TabIndex = 2;
            btnVerSQL.Text = "VerSQL📄";
            btnVerSQL.UseVisualStyleBackColor = false;
            btnVerSQL.Click += btnVerSQL_Click;
            // 
            // btnCargar
            // 
            btnCargar.BackColor = Color.DodgerBlue;
            btnCargar.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCargar.ForeColor = Color.White;
            btnCargar.Location = new Point(135, 95);
            btnCargar.Name = "btnCargar";
            btnCargar.Size = new Size(112, 45);
            btnCargar.TabIndex = 0;
            btnCargar.Text = "Cargar ⬆️";
            btnCargar.UseVisualStyleBackColor = false;
            btnCargar.Click += btnCargar_Click;
            // 
            // Form1
            // 
            ClientSize = new Size(974, 579);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "LabDatos";
            tabControl1.ResumeLayout(false);
            tabDatos.ResumeLayout(false);
            tabDatos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvIndexado).EndInit();
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCiudadanos).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Label lblDirecta, lblBytes;
        private Label lblIndexada;
        private TabControl tabControl1;
        private TabPage tabDatos;
        private TabPage tabPage2;
        private TabPage tabPage1;
        private Button btnAgregar;
        private Button btnBuscar;
        private TextBox txtId;
        private TextBox txtNombre;
        private TextBox txtEdad;
        private TextBox txtBuscar;
        private Label label3;
        private Label label2;
        private Label label1;
        private DataGridView dgvDatos;
        private Label label4;
        private Button btnIndexada;
        private Button btnDirecta;
        private TextBox txtBuscar2;
        private Label lblDirecto;
        private Label lblIndexado;
        private DataGridView dgvIndexado;
        private DataGridView dgvCiudadanos;
        private Button btnVerSQL;
        private Button btnCargar;
        private Button btnMigrar;
        private Button btnCargarDatos;
        private Button btnLimpiar;
        private Button btnSincronizar;
        private ProgressBar progressBar1;
        private Label lblPorcentaje;
        private Label label5;
        private Label label6;
        private Label label7;
        private Button btnSecuencial;
        private Label lblSecuencial;
    }
}