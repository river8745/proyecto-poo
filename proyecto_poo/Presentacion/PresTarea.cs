using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading.Tasks;
using proyecto_poo.Vista;
using proyecto_poo.Modelos;

namespace proyecto_poo.Presentacion
{
    public class PresTarea
    {
        private ITaresView vista;
        private ITareas modelo;
        private BindingSource tareasbindingSource;
        private IEnumerable<ModTareas> tareasList;


        public PresTarea(ITaresView vista, ITareas modelo)
        {
            this.tareasbindingSource = new BindingSource();
            this.vista = vista;
            this.modelo = modelo;
            this.vista.SearchEvent += SearchTareas;
            this.vista.AddNewEvent += AddNewTareas;
            this.vista.EditEvent += LoadSelectedTareasToEdit;
            this.vista.DeleteEvent += DeleteSelectedTareas;
            this.vista.SaveEvent += SaveTareas;
            this.vista.CancelEvent += CancelAction;
            this.vista.SetTareasListBindingSource(tareasbindingSource);
            LoadAllTareasList();
            this.vista.Show();
        }

        private void LoadAllTareasList()
        {
            tareasList = modelo.GetAll();
            tareasbindingSource.DataSource = tareasList;
        }
        private void SearchTareas(object? sender, EventArgs e)
        {
            bool emptyValue = string.IsNullOrWhiteSpace(this.vista.SearchValue);
            if (emptyValue == false)
                tareasList = modelo.GetByValue(this.vista.SearchValue);
            else
                tareasList = modelo.GetAll();
            tareasbindingSource.DataSource = tareasList;

        }

        private void CancelAction(object? sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void SaveTareas(object? sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void DeleteSelectedTareas(object? sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void LoadSelectedTareasToEdit(object? sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void AddNewTareas(object? sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

      
    }
}
