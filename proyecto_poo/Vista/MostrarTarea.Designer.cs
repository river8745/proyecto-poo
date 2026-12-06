namespace proyecto_poo.Vista
{
    partial class MostrarTarea
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            panel1 = new Panel();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            tabPage2 = new TabPage();
            dataGridView1 = new DataGridView();
            label2 = new Label();
            txtSearch = new TextBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            label3 = new Label();
            label4 = new Label();
            txtIdTareas = new TextBox();
            txtIdEdificio = new TextBox();
            txtIdPersonal = new TextBox();
            txtTarea = new TextBox();
            txtDetalle = new TextBox();
            cmbPrioridad = new ComboBox();
            dtpFecha = new DateTimePicker();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            panel1.SuspendLayout();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.HighlightText;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(49, 15);
            label1.Name = "label1";
            label1.Size = new Size(65, 28);
            label1.TabIndex = 0;
            label1.Text = "Tareas";
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ButtonHighlight;
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 65);
            panel1.TabIndex = 1;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 65);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(800, 385);
            tabControl1.TabIndex = 2;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(button4);
            tabPage1.Controls.Add(button3);
            tabPage1.Controls.Add(button2);
            tabPage1.Controls.Add(button1);
            tabPage1.Controls.Add(txtSearch);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(dataGridView1);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(792, 352);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Lista de tarea";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(label9);
            tabPage2.Controls.Add(label8);
            tabPage2.Controls.Add(label7);
            tabPage2.Controls.Add(label6);
            tabPage2.Controls.Add(label5);
            tabPage2.Controls.Add(dtpFecha);
            tabPage2.Controls.Add(cmbPrioridad);
            tabPage2.Controls.Add(txtDetalle);
            tabPage2.Controls.Add(txtTarea);
            tabPage2.Controls.Add(txtIdPersonal);
            tabPage2.Controls.Add(txtIdEdificio);
            tabPage2.Controls.Add(txtIdTareas);
            tabPage2.Controls.Add(label4);
            tabPage2.Controls.Add(label3);
            tabPage2.Controls.Add(button6);
            tabPage2.Controls.Add(button5);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(792, 352);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Detalle de Tarea";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(24, 69);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(636, 277);
            dataGridView1.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(24, 22);
            label2.Name = "label2";
            label2.Size = new Size(52, 20);
            label2.TabIndex = 1;
            label2.Text = "Buscar";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(82, 22);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(474, 27);
            txtSearch.TabIndex = 2;
            // 
            // button1
            // 
            button1.Location = new Point(566, 21);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 3;
            button1.Text = "Buscar";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(690, 69);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 4;
            button2.Text = "Agregar";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(690, 104);
            button3.Name = "button3";
            button3.Size = new Size(94, 29);
            button3.TabIndex = 5;
            button3.Text = "Editar";
            button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Location = new Point(692, 139);
            button4.Name = "button4";
            button4.Size = new Size(94, 29);
            button4.TabIndex = 6;
            button4.Text = "Borrar";
            button4.UseVisualStyleBackColor = true;
            // 
            // button5
            // 
            button5.Location = new Point(408, 291);
            button5.Name = "button5";
            button5.Size = new Size(138, 29);
            button5.TabIndex = 0;
            button5.Text = "Guardar";
            button5.UseVisualStyleBackColor = true;
            // 
            // button6
            // 
            button6.Location = new Point(591, 291);
            button6.Name = "button6";
            button6.Size = new Size(138, 29);
            button6.TabIndex = 1;
            button6.Text = "Cancelar";
            button6.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(45, 25);
            label3.Name = "label3";
            label3.Size = new Size(61, 20);
            label3.TabIndex = 2;
            label3.Text = "Id Tarea";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(45, 81);
            label4.Name = "label4";
            label4.Size = new Size(76, 20);
            label4.TabIndex = 3;
            label4.Text = "Id Edificio";
            // 
            // txtIdTareas
            // 
            txtIdTareas.Location = new Point(116, 25);
            txtIdTareas.Name = "txtIdTareas";
            txtIdTareas.Size = new Size(125, 27);
            txtIdTareas.TabIndex = 4;
            // 
            // txtIdEdificio
            // 
            txtIdEdificio.Location = new Point(116, 78);
            txtIdEdificio.Name = "txtIdEdificio";
            txtIdEdificio.Size = new Size(125, 27);
            txtIdEdificio.TabIndex = 5;
            // 
            // txtIdPersonal
            // 
            txtIdPersonal.Location = new Point(116, 132);
            txtIdPersonal.Name = "txtIdPersonal";
            txtIdPersonal.Size = new Size(125, 27);
            txtIdPersonal.TabIndex = 6;
            // 
            // txtTarea
            // 
            txtTarea.Location = new Point(116, 185);
            txtTarea.Name = "txtTarea";
            txtTarea.Size = new Size(125, 27);
            txtTarea.TabIndex = 7;
            // 
            // txtDetalle
            // 
            txtDetalle.Location = new Point(408, 22);
            txtDetalle.Name = "txtDetalle";
            txtDetalle.Size = new Size(125, 27);
            txtDetalle.TabIndex = 8;
            // 
            // cmbPrioridad
            // 
            cmbPrioridad.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPrioridad.Location = new Point(408, 74);
            cmbPrioridad.Name = "cmbPrioridad";
            cmbPrioridad.Size = new Size(125, 28);
            cmbPrioridad.TabIndex = 9;
            cmbPrioridad.Items.AddRange(new object[] { "Alta", "Media", "Baja" });
            // 
            // dtpFecha
            // 
            dtpFecha.Location = new Point(408, 132);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(125, 27);
            dtpFecha.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(45, 135);
            label5.Name = "label5";
            label5.Size = new Size(81, 20);
            label5.TabIndex = 11;
            label5.Text = "Id Personal";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(45, 192);
            label6.Name = "label6";
            label6.Size = new Size(50, 20);
            label6.TabIndex = 12;
            label6.Text = "Tareas";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(339, 29);
            label7.Name = "label7";
            label7.Size = new Size(63, 20);
            label7.TabIndex = 13;
            label7.Text = "Detalles";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(339, 77);
            label8.Name = "label8";
            label8.Size = new Size(70, 20);
            label8.TabIndex = 14;
            label8.Text = "Prioridad";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(339, 135);
            label9.Name = "label9";
            label9.Size = new Size(47, 20);
            label9.TabIndex = 15;
            label9.Text = "Fecha";
            // 
            // MostrarTarea
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tabControl1);
            Controls.Add(panel1);
            Name = "MostrarTarea";
            Text = "MostrarTarea";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private Button button4;
        private Button button3;
        private Button button2;
        private Button button1;
        private TextBox txtSearch;
        private Label label2;
        private DataGridView dataGridView1;
        private TabPage tabPage2;
        private Button button6;
        private Button button5;
        private Label label4;
        private Label label3;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private DateTimePicker dtpFecha;
        private ComboBox cmbPrioridad;
        private TextBox txtDetalle;
        private TextBox txtTarea;
        private TextBox txtIdPersonal;
        private TextBox txtIdEdificio;
        private TextBox txtIdTareas;
    }
}