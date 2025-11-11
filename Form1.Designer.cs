namespace Proyecto
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblLista = new System.Windows.Forms.Label();
            this.dgvLibros = new System.Windows.Forms.DataGridView();
            this.gbRegistro = new System.Windows.Forms.GroupBox();
            this.btnRegistrar = new System.Windows.Forms.Button();
            this.txtISBN = new System.Windows.Forms.TextBox();
            this.lblISBN = new System.Windows.Forms.Label();
            this.txtAnio = new System.Windows.Forms.TextBox();
            this.lblAnio = new System.Windows.Forms.Label();
            this.txtAutor = new System.Windows.Forms.TextBox();
            this.lblAutor = new System.Windows.Forms.Label();
            this.txtTitulo = new System.Windows.Forms.TextBox();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.gbBusqueda = new System.Windows.Forms.GroupBox();
            this.btnOrdenar = new System.Windows.Forms.Button();
            this.lblAlgoritmo = new System.Windows.Forms.Label();
            this.cbAlgoritmo = new System.Windows.Forms.ComboBox();
            this.cbCampoOrden = new System.Windows.Forms.ComboBox();
            this.lblCampoOrden = new System.Windows.Forms.Label();
            this.btnMostrar = new System.Windows.Forms.Button();
            this.btnBuscar = new System.Windows.Forms.Button();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.gbPrestamo = new System.Windows.Forms.GroupBox();
            this.btnAtenderPrestamo = new System.Windows.Forms.Button();
            this.btnSolicitarPrestamo = new System.Windows.Forms.Button();
            this.txtTituloPrestamo = new System.Windows.Forms.TextBox();
            this.lblTituloPrestamo = new System.Windows.Forms.Label();
            this.txtUsuarioPrestamo = new System.Windows.Forms.TextBox();
            this.lblUsuarioPrestamo = new System.Windows.Forms.Label();
            this.gbDevolucion = new System.Windows.Forms.GroupBox();
            this.btnMostrarHistorial = new System.Windows.Forms.Button();
            this.btnRegistrarDevolucion = new System.Windows.Forms.Button();
            this.txtObsDevolucion = new System.Windows.Forms.TextBox();
            this.lblObsDevolucion = new System.Windows.Forms.Label();
            this.txtTituloDevolucion = new System.Windows.Forms.TextBox();
            this.lblTituloDevolucion = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLibros)).BeginInit();
            this.gbRegistro.SuspendLayout();
            this.gbBusqueda.SuspendLayout();
            this.gbPrestamo.SuspendLayout();
            this.gbDevolucion.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblLista
            // 
            this.lblLista.AutoSize = true;
            this.lblLista.Location = new System.Drawing.Point(942, 36);
            this.lblLista.Name = "lblLista";
            this.lblLista.Size = new System.Drawing.Size(189, 20);
            this.lblLista.TabIndex = 0;
            this.lblLista.Text = "Lista de libros registrados";
            this.lblLista.Click += new System.EventHandler(this.lblLista_Click);
            // 
            // dgvLibros
            // 
            this.dgvLibros.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvLibros.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvLibros.Location = new System.Drawing.Point(576, 80);
            this.dgvLibros.Name = "dgvLibros";
            this.dgvLibros.ReadOnly = true;
            this.dgvLibros.RowHeadersWidth = 62;
            this.dgvLibros.RowTemplate.Height = 28;
            this.dgvLibros.Size = new System.Drawing.Size(866, 198);
            this.dgvLibros.TabIndex = 1;
            // 
            // gbRegistro
            // 
            this.gbRegistro.Controls.Add(this.btnRegistrar);
            this.gbRegistro.Controls.Add(this.txtISBN);
            this.gbRegistro.Controls.Add(this.lblISBN);
            this.gbRegistro.Controls.Add(this.txtAnio);
            this.gbRegistro.Controls.Add(this.lblAnio);
            this.gbRegistro.Controls.Add(this.txtAutor);
            this.gbRegistro.Controls.Add(this.lblAutor);
            this.gbRegistro.Controls.Add(this.txtTitulo);
            this.gbRegistro.Controls.Add(this.lblTitulo);
            this.gbRegistro.Location = new System.Drawing.Point(593, 371);
            this.gbRegistro.Name = "gbRegistro";
            this.gbRegistro.Size = new System.Drawing.Size(270, 272);
            this.gbRegistro.TabIndex = 2;
            this.gbRegistro.TabStop = false;
            this.gbRegistro.Text = "Registrar nuevo libro";
            // 
            // btnRegistrar
            // 
            this.btnRegistrar.Location = new System.Drawing.Point(63, 216);
            this.btnRegistrar.Name = "btnRegistrar";
            this.btnRegistrar.Size = new System.Drawing.Size(159, 34);
            this.btnRegistrar.TabIndex = 8;
            this.btnRegistrar.Text = "Registrar libro";
            this.btnRegistrar.UseVisualStyleBackColor = true;
            this.btnRegistrar.Click += new System.EventHandler(this.btnRegistrar_Click);
            // 
            // txtISBN
            // 
            this.txtISBN.Location = new System.Drawing.Point(168, 150);
            this.txtISBN.Name = "txtISBN";
            this.txtISBN.Size = new System.Drawing.Size(100, 26);
            this.txtISBN.TabIndex = 7;
            // 
            // lblISBN
            // 
            this.lblISBN.AutoSize = true;
            this.lblISBN.Location = new System.Drawing.Point(215, 112);
            this.lblISBN.Name = "lblISBN";
            this.lblISBN.Size = new System.Drawing.Size(27, 20);
            this.lblISBN.TabIndex = 6;
            this.lblISBN.Text = "Id:";
            // 
            // txtAnio
            // 
            this.txtAnio.Location = new System.Drawing.Point(0, 150);
            this.txtAnio.Name = "txtAnio";
            this.txtAnio.Size = new System.Drawing.Size(100, 26);
            this.txtAnio.TabIndex = 5;
            // 
            // lblAnio
            // 
            this.lblAnio.AutoSize = true;
            this.lblAnio.Location = new System.Drawing.Point(28, 112);
            this.lblAnio.Name = "lblAnio";
            this.lblAnio.Size = new System.Drawing.Size(42, 20);
            this.lblAnio.TabIndex = 4;
            this.lblAnio.Text = "Año:";
            this.lblAnio.Click += new System.EventHandler(this.label3_Click);
            // 
            // txtAutor
            // 
            this.txtAutor.Location = new System.Drawing.Point(168, 64);
            this.txtAutor.Name = "txtAutor";
            this.txtAutor.Size = new System.Drawing.Size(100, 26);
            this.txtAutor.TabIndex = 3;
            // 
            // lblAutor
            // 
            this.lblAutor.AutoSize = true;
            this.lblAutor.Location = new System.Drawing.Point(196, 26);
            this.lblAutor.Name = "lblAutor";
            this.lblAutor.Size = new System.Drawing.Size(52, 20);
            this.lblAutor.TabIndex = 2;
            this.lblAutor.Text = "Autor:";
            // 
            // txtTitulo
            // 
            this.txtTitulo.Location = new System.Drawing.Point(0, 64);
            this.txtTitulo.Name = "txtTitulo";
            this.txtTitulo.Size = new System.Drawing.Size(100, 26);
            this.txtTitulo.TabIndex = 1;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Location = new System.Drawing.Point(28, 26);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(51, 20);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Título:";
            // 
            // gbBusqueda
            // 
            this.gbBusqueda.Controls.Add(this.btnOrdenar);
            this.gbBusqueda.Controls.Add(this.lblAlgoritmo);
            this.gbBusqueda.Controls.Add(this.cbAlgoritmo);
            this.gbBusqueda.Controls.Add(this.cbCampoOrden);
            this.gbBusqueda.Controls.Add(this.lblCampoOrden);
            this.gbBusqueda.Controls.Add(this.btnMostrar);
            this.gbBusqueda.Controls.Add(this.btnBuscar);
            this.gbBusqueda.Controls.Add(this.txtBuscar);
            this.gbBusqueda.Controls.Add(this.lblBuscar);
            this.gbBusqueda.Location = new System.Drawing.Point(1007, 371);
            this.gbBusqueda.Name = "gbBusqueda";
            this.gbBusqueda.Size = new System.Drawing.Size(408, 319);
            this.gbBusqueda.TabIndex = 3;
            this.gbBusqueda.TabStop = false;
            this.gbBusqueda.Text = "Buscar y ordenar libros";
            // 
            // btnOrdenar
            // 
            this.btnOrdenar.Location = new System.Drawing.Point(174, 270);
            this.btnOrdenar.Name = "btnOrdenar";
            this.btnOrdenar.Size = new System.Drawing.Size(89, 43);
            this.btnOrdenar.TabIndex = 8;
            this.btnOrdenar.Text = "Ordenar";
            this.btnOrdenar.UseVisualStyleBackColor = true;
            this.btnOrdenar.Click += new System.EventHandler(this.btnOrdenar_Click);
            // 
            // lblAlgoritmo
            // 
            this.lblAlgoritmo.AutoSize = true;
            this.lblAlgoritmo.Location = new System.Drawing.Point(280, 193);
            this.lblAlgoritmo.Name = "lblAlgoritmo";
            this.lblAlgoritmo.Size = new System.Drawing.Size(80, 20);
            this.lblAlgoritmo.TabIndex = 7;
            this.lblAlgoritmo.Text = "Algoritmo:";
            // 
            // cbAlgoritmo
            // 
            this.cbAlgoritmo.FormattingEnabled = true;
            this.cbAlgoritmo.Location = new System.Drawing.Point(263, 216);
            this.cbAlgoritmo.Name = "cbAlgoritmo";
            this.cbAlgoritmo.Size = new System.Drawing.Size(121, 28);
            this.cbAlgoritmo.TabIndex = 6;
            // 
            // cbCampoOrden
            // 
            this.cbCampoOrden.FormattingEnabled = true;
            this.cbCampoOrden.Location = new System.Drawing.Point(52, 216);
            this.cbCampoOrden.Name = "cbCampoOrden";
            this.cbCampoOrden.Size = new System.Drawing.Size(121, 28);
            this.cbCampoOrden.TabIndex = 5;
            // 
            // lblCampoOrden
            // 
            this.lblCampoOrden.AutoSize = true;
            this.lblCampoOrden.Location = new System.Drawing.Point(64, 193);
            this.lblCampoOrden.Name = "lblCampoOrden";
            this.lblCampoOrden.Size = new System.Drawing.Size(98, 20);
            this.lblCampoOrden.TabIndex = 4;
            this.lblCampoOrden.Text = "Ordenar por:";
            this.lblCampoOrden.Click += new System.EventHandler(this.lblCampoOrden_Click);
            // 
            // btnMostrar
            // 
            this.btnMostrar.Location = new System.Drawing.Point(198, 84);
            this.btnMostrar.Name = "btnMostrar";
            this.btnMostrar.Size = new System.Drawing.Size(129, 36);
            this.btnMostrar.TabIndex = 3;
            this.btnMostrar.Text = "Mostrar todos";
            this.btnMostrar.UseVisualStyleBackColor = true;
            this.btnMostrar.Click += new System.EventHandler(this.btnMostrar_Click);
            // 
            // btnBuscar
            // 
            this.btnBuscar.Location = new System.Drawing.Point(75, 88);
            this.btnBuscar.Name = "btnBuscar";
            this.btnBuscar.Size = new System.Drawing.Size(100, 29);
            this.btnBuscar.TabIndex = 2;
            this.btnBuscar.Text = "Buscar";
            this.btnBuscar.UseVisualStyleBackColor = true;
            this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
            // 
            // txtBuscar
            // 
            this.txtBuscar.Location = new System.Drawing.Point(145, 49);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(100, 26);
            this.txtBuscar.TabIndex = 1;
            this.txtBuscar.TextChanged += new System.EventHandler(this.txtBuscar_TextChanged);
            // 
            // lblBuscar
            // 
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Location = new System.Drawing.Point(118, 26);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Size = new System.Drawing.Size(171, 20);
            this.lblBuscar.TabIndex = 0;
            this.lblBuscar.Text = "Buscar (Título o Autor):";
            // 
            // gbPrestamo
            // 
            this.gbPrestamo.Controls.Add(this.btnAtenderPrestamo);
            this.gbPrestamo.Controls.Add(this.btnSolicitarPrestamo);
            this.gbPrestamo.Controls.Add(this.txtTituloPrestamo);
            this.gbPrestamo.Controls.Add(this.lblTituloPrestamo);
            this.gbPrestamo.Controls.Add(this.txtUsuarioPrestamo);
            this.gbPrestamo.Controls.Add(this.lblUsuarioPrestamo);
            this.gbPrestamo.Location = new System.Drawing.Point(532, 735);
            this.gbPrestamo.Name = "gbPrestamo";
            this.gbPrestamo.Size = new System.Drawing.Size(351, 189);
            this.gbPrestamo.TabIndex = 4;
            this.gbPrestamo.TabStop = false;
            this.gbPrestamo.Text = "Prestamo";
            // 
            // btnAtenderPrestamo
            // 
            this.btnAtenderPrestamo.Location = new System.Drawing.Point(180, 125);
            this.btnAtenderPrestamo.Name = "btnAtenderPrestamo";
            this.btnAtenderPrestamo.Size = new System.Drawing.Size(123, 48);
            this.btnAtenderPrestamo.TabIndex = 5;
            this.btnAtenderPrestamo.Text = "Atender siguiente";
            this.btnAtenderPrestamo.UseVisualStyleBackColor = true;
            this.btnAtenderPrestamo.Click += new System.EventHandler(this.btnAtenderPrestamo_Click);
            // 
            // btnSolicitarPrestamo
            // 
            this.btnSolicitarPrestamo.Location = new System.Drawing.Point(6, 119);
            this.btnSolicitarPrestamo.Name = "btnSolicitarPrestamo";
            this.btnSolicitarPrestamo.Size = new System.Drawing.Size(133, 58);
            this.btnSolicitarPrestamo.TabIndex = 4;
            this.btnSolicitarPrestamo.Text = "Solicitar préstamo";
            this.btnSolicitarPrestamo.UseVisualStyleBackColor = true;
            this.btnSolicitarPrestamo.Click += new System.EventHandler(this.btnSolicitarPrestamo_Click);
            // 
            // txtTituloPrestamo
            // 
            this.txtTituloPrestamo.Location = new System.Drawing.Point(183, 76);
            this.txtTituloPrestamo.Name = "txtTituloPrestamo";
            this.txtTituloPrestamo.Size = new System.Drawing.Size(100, 26);
            this.txtTituloPrestamo.TabIndex = 3;
            this.txtTituloPrestamo.TextChanged += new System.EventHandler(this.txtTituloPrestamo_TextChanged);
            // 
            // lblTituloPrestamo
            // 
            this.lblTituloPrestamo.AutoSize = true;
            this.lblTituloPrestamo.Location = new System.Drawing.Point(210, 52);
            this.lblTituloPrestamo.Name = "lblTituloPrestamo";
            this.lblTituloPrestamo.Size = new System.Drawing.Size(48, 20);
            this.lblTituloPrestamo.TabIndex = 2;
            this.lblTituloPrestamo.Text = "Libro:";
            // 
            // txtUsuarioPrestamo
            // 
            this.txtUsuarioPrestamo.Location = new System.Drawing.Point(6, 75);
            this.txtUsuarioPrestamo.Name = "txtUsuarioPrestamo";
            this.txtUsuarioPrestamo.Size = new System.Drawing.Size(100, 26);
            this.txtUsuarioPrestamo.TabIndex = 1;
            // 
            // lblUsuarioPrestamo
            // 
            this.lblUsuarioPrestamo.AutoSize = true;
            this.lblUsuarioPrestamo.Location = new System.Drawing.Point(20, 52);
            this.lblUsuarioPrestamo.Name = "lblUsuarioPrestamo";
            this.lblUsuarioPrestamo.Size = new System.Drawing.Size(68, 20);
            this.lblUsuarioPrestamo.TabIndex = 0;
            this.lblUsuarioPrestamo.Text = "Usuario:";
            // 
            // gbDevolucion
            // 
            this.gbDevolucion.Controls.Add(this.btnMostrarHistorial);
            this.gbDevolucion.Controls.Add(this.btnRegistrarDevolucion);
            this.gbDevolucion.Controls.Add(this.txtObsDevolucion);
            this.gbDevolucion.Controls.Add(this.lblObsDevolucion);
            this.gbDevolucion.Controls.Add(this.txtTituloDevolucion);
            this.gbDevolucion.Controls.Add(this.lblTituloDevolucion);
            this.gbDevolucion.Location = new System.Drawing.Point(1025, 723);
            this.gbDevolucion.Name = "gbDevolucion";
            this.gbDevolucion.Size = new System.Drawing.Size(366, 201);
            this.gbDevolucion.TabIndex = 5;
            this.gbDevolucion.TabStop = false;
            this.gbDevolucion.Text = "Devolucion";
            // 
            // btnMostrarHistorial
            // 
            this.btnMostrarHistorial.Location = new System.Drawing.Point(212, 126);
            this.btnMostrarHistorial.Name = "btnMostrarHistorial";
            this.btnMostrarHistorial.Size = new System.Drawing.Size(97, 59);
            this.btnMostrarHistorial.TabIndex = 11;
            this.btnMostrarHistorial.Text = "Ver historial";
            this.btnMostrarHistorial.UseVisualStyleBackColor = true;
            this.btnMostrarHistorial.Click += new System.EventHandler(this.btnMostrarHistorial_Click);
            // 
            // btnRegistrarDevolucion
            // 
            this.btnRegistrarDevolucion.Location = new System.Drawing.Point(55, 126);
            this.btnRegistrarDevolucion.Name = "btnRegistrarDevolucion";
            this.btnRegistrarDevolucion.Size = new System.Drawing.Size(100, 59);
            this.btnRegistrarDevolucion.TabIndex = 10;
            this.btnRegistrarDevolucion.Text = "Registrar devolución";
            this.btnRegistrarDevolucion.UseVisualStyleBackColor = true;
            this.btnRegistrarDevolucion.Click += new System.EventHandler(this.btnRegistrarDevolucion_Click);
            // 
            // txtObsDevolucion
            // 
            this.txtObsDevolucion.Location = new System.Drawing.Point(212, 77);
            this.txtObsDevolucion.Name = "txtObsDevolucion";
            this.txtObsDevolucion.Size = new System.Drawing.Size(100, 26);
            this.txtObsDevolucion.TabIndex = 9;
            // 
            // lblObsDevolucion
            // 
            this.lblObsDevolucion.AutoSize = true;
            this.lblObsDevolucion.Location = new System.Drawing.Point(208, 41);
            this.lblObsDevolucion.Name = "lblObsDevolucion";
            this.lblObsDevolucion.Size = new System.Drawing.Size(118, 20);
            this.lblObsDevolucion.TabIndex = 8;
            this.lblObsDevolucion.Text = "Observaciones:";
            // 
            // txtTituloDevolucion
            // 
            this.txtTituloDevolucion.Location = new System.Drawing.Point(55, 64);
            this.txtTituloDevolucion.Name = "txtTituloDevolucion";
            this.txtTituloDevolucion.Size = new System.Drawing.Size(100, 26);
            this.txtTituloDevolucion.TabIndex = 7;
            // 
            // lblTituloDevolucion
            // 
            this.lblTituloDevolucion.AutoSize = true;
            this.lblTituloDevolucion.Location = new System.Drawing.Point(82, 41);
            this.lblTituloDevolucion.Name = "lblTituloDevolucion";
            this.lblTituloDevolucion.Size = new System.Drawing.Size(51, 20);
            this.lblTituloDevolucion.TabIndex = 6;
            this.lblTituloDevolucion.Text = "Título:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(1898, 1024);
            this.Controls.Add(this.gbDevolucion);
            this.Controls.Add(this.gbPrestamo);
            this.Controls.Add(this.gbBusqueda);
            this.Controls.Add(this.gbRegistro);
            this.Controls.Add(this.dgvLibros);
            this.Controls.Add(this.lblLista);
            this.Name = "Form1";
            this.Text = "Sistema de Gestión de Biblioteca";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLibros)).EndInit();
            this.gbRegistro.ResumeLayout(false);
            this.gbRegistro.PerformLayout();
            this.gbBusqueda.ResumeLayout(false);
            this.gbBusqueda.PerformLayout();
            this.gbPrestamo.ResumeLayout(false);
            this.gbPrestamo.PerformLayout();
            this.gbDevolucion.ResumeLayout(false);
            this.gbDevolucion.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblLista;
        private System.Windows.Forms.DataGridView dgvLibros;
        private System.Windows.Forms.GroupBox gbRegistro;
        private System.Windows.Forms.Button btnRegistrar;
        private System.Windows.Forms.TextBox txtISBN;
        private System.Windows.Forms.Label lblISBN;
        private System.Windows.Forms.TextBox txtAnio;
        private System.Windows.Forms.Label lblAnio;
        private System.Windows.Forms.TextBox txtAutor;
        private System.Windows.Forms.Label lblAutor;
        private System.Windows.Forms.TextBox txtTitulo;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.GroupBox gbBusqueda;
        private System.Windows.Forms.Label lblAlgoritmo;
        private System.Windows.Forms.ComboBox cbAlgoritmo;
        private System.Windows.Forms.ComboBox cbCampoOrden;
        private System.Windows.Forms.Label lblCampoOrden;
        private System.Windows.Forms.Button btnMostrar;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.Button btnOrdenar;
        private System.Windows.Forms.GroupBox gbPrestamo;
        private System.Windows.Forms.Button btnAtenderPrestamo;
        private System.Windows.Forms.Button btnSolicitarPrestamo;
        private System.Windows.Forms.TextBox txtTituloPrestamo;
        private System.Windows.Forms.Label lblTituloPrestamo;
        private System.Windows.Forms.TextBox txtUsuarioPrestamo;
        private System.Windows.Forms.Label lblUsuarioPrestamo;
        private System.Windows.Forms.GroupBox gbDevolucion;
        private System.Windows.Forms.Button btnMostrarHistorial;
        private System.Windows.Forms.Button btnRegistrarDevolucion;
        private System.Windows.Forms.TextBox txtObsDevolucion;
        private System.Windows.Forms.Label lblObsDevolucion;
        private System.Windows.Forms.TextBox txtTituloDevolucion;
        private System.Windows.Forms.Label lblTituloDevolucion;
    }
}

