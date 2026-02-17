using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Indexado
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtMatricula = new TextBox();
            txtCarrera = new TextBox();
            txtNombre = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            dgvDatos = new DataGridView();
            btnGuardar = new Button();
            btnEliminar = new Button();
            btnCopiar = new Button();
            btnMover = new Button();
            btnBuscar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDatos).BeginInit();
            SuspendLayout();
            // 
            // txtMatricula
            // 
            txtMatricula.Location = new Point(107, 119);
            txtMatricula.Name = "txtMatricula";
            txtMatricula.Size = new Size(100, 23);
            txtMatricula.TabIndex = 0;
            // 
            // txtCarrera
            // 
            txtCarrera.Location = new Point(107, 176);
            txtCarrera.Name = "txtCarrera";
            txtCarrera.Size = new Size(100, 23);
            txtCarrera.TabIndex = 1;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(107, 64);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(100, 23);
            txtNombre.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
            label1.Location = new Point(31, 70);
            label1.Name = "label1";
            label1.Size = new Size(55, 17);
            label1.TabIndex = 3;
            label1.Text = "Nombre";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
            label2.Location = new Point(31, 125);
            label2.Name = "label2";
            label2.Size = new Size(65, 17);
            label2.TabIndex = 4;
            label2.Text = "Matricula";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic);
            label3.Location = new Point(37, 182);
            label3.Name = "label3";
            label3.Size = new Size(52, 17);
            label3.TabIndex = 5;
            label3.Text = "Carrera";
            // 
            // dgvDatos
            // 
            dgvDatos.BackgroundColor = SystemColors.ActiveCaption;
            dgvDatos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDatos.GridColor = SystemColors.ScrollBar;
            dgvDatos.Location = new Point(213, 29);
            dgvDatos.Name = "dgvDatos";
            dgvDatos.Size = new Size(627, 317);
            dgvDatos.TabIndex = 6;
            // 
            // btnGuardar
            // 
            btnGuardar.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            btnGuardar.Location = new Point(305, 370);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(93, 37);
            btnGuardar.TabIndex = 7;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            btnEliminar.Location = new Point(404, 370);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(93, 37);
            btnEliminar.TabIndex = 8;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnCopiar
            // 
            btnCopiar.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            btnCopiar.Location = new Point(503, 370);
            btnCopiar.Name = "btnCopiar";
            btnCopiar.Size = new Size(93, 37);
            btnCopiar.TabIndex = 9;
            btnCopiar.Text = "Copiar";
            btnCopiar.UseVisualStyleBackColor = true;
            btnCopiar.Click += btnCopiar_Click;
            // 
            // btnMover
            // 
                btnMover.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            btnMover.Location = new Point(602, 370);
            btnMover.Name = "btnMover";
            btnMover.Size = new Size(93, 37);
            btnMover.TabIndex = 10;
            btnMover.Text = "Mover";
            btnMover.UseVisualStyleBackColor = true;
            btnMover.Click += btnMover_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            btnBuscar.Location = new Point(446, 422);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(93, 37);
            btnBuscar.TabIndex = 11;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(967, 526);
            Controls.Add(btnBuscar);
            Controls.Add(btnMover);
            Controls.Add(btnCopiar);
            Controls.Add(btnEliminar);
            Controls.Add(btnGuardar);
            Controls.Add(dgvDatos);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtNombre);
            Controls.Add(txtCarrera);
            Controls.Add(txtMatricula);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvDatos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }



        private TextBox txtMatricula;
        private TextBox txtCarrera;
        private TextBox txtNombre;
        private Label label1;
        private Label label2;
        private Label label3;
        private DataGridView dgvDatos;
        private Button btnGuardar;
        private Button btnEliminar;
        private Button btnCopiar;
        private Button btnMover;
        private Button btnBuscar;
    }
}

