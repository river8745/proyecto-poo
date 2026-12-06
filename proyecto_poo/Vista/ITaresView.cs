using System;
using System.Collections.Generic;
using System.Text;

namespace proyecto_poo.Vista
{
    public interface ITaresView
    {
        string idTareas { get; set; }
        string idEdificio { get; set; }
        string idPersonal { get; set; }
        string Tarea { get; set; }
        string Detalle { get; set; }
        string Prioridad { get; set; }
        string Fecha { get; set; }

        string searchValue { get; set; }
        bool isEdit { get; set; }
        bool isSuccessful { get; set; }
        string message { get; set; }

        //eventos
        event EventHandler SearchEvent;
        event EventHandler AddNewEvent;
        event EventHandler EditEvent;
        event EventHandler DeleteEvent;
        event EventHandler SaveEvent;
        event EventHandler CancelEvent;


        //metodos
        void SetTareasListBindingSource(BindingSource tareasList);
        void Show();

    }
}
