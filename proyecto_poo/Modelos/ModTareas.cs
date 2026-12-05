using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace proyecto_poo.Modelos
{
    public class ModTareas
    {
        private int idTareas;
        private int idEdificio;
        private int idPersonal;
        private string Tarea;
        private string Detalle;
        private string Prioridad;
        private string Fecha;

        [DisplayName("IdTareas")]
        public int IdTareas 
                    { get => idTareas; set => idTareas = value; }
        [DisplayName("IdEdificio")]
        public int IdEdificio 
                    { get => idEdificio; set => idEdificio = value; }
        [DisplayName("IdPersonal")]
        public int IdPersonal 
                    { get => idPersonal; set => idPersonal = value; }

        [DisplayName("Nombre de la Tarea")]
        [Required(ErrorMessage = "El nombre de la tarea es obligatorio")]
        [StringLength(80, ErrorMessage = "El nombre de la tarea no puede exceder los 80 caracteres")]
        public string Tarea1 
                    { get => Tarea; set => Tarea = value; }

        [DisplayName("Detalle")]
        [Required(ErrorMessage = "El detalle es obligatorio")]
        [StringLength(80, ErrorMessage = "El Detalle no puede exceder los 80 caracteres")]
        public string Detalle1 
                    { get => Detalle; set => Detalle = value; }

        [DisplayName("Nombre de la Prioridad")]
        [Required(ErrorMessage = "El nombre de la Prioridad es obligatorio")]
        [StringLength(80, ErrorMessage = "El nombre de la Prioridad no puede exceder los 80 caracteres")]
        public string Prioridad1 
                    { get => Prioridad; set => Prioridad = value; }

        [DisplayName("Dia que se realiza")]
        [Required(ErrorMessage = "La Fecha es obligatoria")]
        [StringLength(100, ErrorMessage = "La Fecha no puede exceder los 100 caracteres")]
        public string Fecha1 
                    { get => Fecha; set => Fecha = value; }
    
    }
}
