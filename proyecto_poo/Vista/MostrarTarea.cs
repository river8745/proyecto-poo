using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace proyecto_poo.Vista
{
    public partial class MostrarTarea : Form, ITaresView
    {
        public MostrarTarea()
        {
            InitializeComponent();
            AssociateAndRaiseViewEvents();
            tabControl1.TabPages.Remove(tabPage2);
            btnClose.Click += delegate { this.Close(); };
        }

        private void AssociateAndRaiseViewEvents()
        {
            btnSearch.Click += delegate
            {
                SearchEvent?.Invoke(this, EventArgs.Empty);
            };
        } 

        private bool _isEdit;
        private bool _isSuccessful;
        private string _message;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string idTareas
        {
            get => txtIdTareas.Text;
            set => txtIdTareas.Text = value;
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string idEdificio
        {
            get { return txtIdEdificio.Text; }
            set { txtIdEdificio.Text = value; }
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string idPersonal
        {
            get { return txtIdPersonal.Text; }
            set { txtIdPersonal.Text = value; }
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Tarea
        {
            get { return txtTarea.Text; }   
            set { txtTarea.Text = value; }
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Detalle
        {
            get { return txtDetalle.Text; }
            set { txtDetalle.Text = value; }
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Prioridad
        {
            get { return cmbPrioridad.Text; }
            set { cmbPrioridad.Text = value; }
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string Fecha
        {
            get { return dtpFecha.Value.ToString("yyyy-MM-dd"); }
            set { dtpFecha.Text = value; }
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string searchValue
        {
            get { return txtSearch.Text; }
            set { txtSearch.Text = value; }
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool isEdit
        {
            get { return _isEdit; }
            set { _isEdit = value; }
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool isSuccessful
        {
            get { return _isSuccessful; }
            set { _isSuccessful = value; }
        }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string message
        {
            get { return _message; }
            set { _message = value; }
        }



        public event EventHandler SearchEvent;
        public event EventHandler AddNewEvent;
        public event EventHandler EditEvent;
        public event EventHandler DeleteEvent;
        public event EventHandler SaveEvent;
        public event EventHandler CancelEvent;

        public void SetTareasListBindingSource(BindingSource tareasList)
        {
           dataGridView1.DataSource = tareasList;
        }
    }
}
