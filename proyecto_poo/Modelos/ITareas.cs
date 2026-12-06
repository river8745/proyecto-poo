using System;
using System.Collections.Generic;
using System.Text;

namespace proyecto_poo.Modelos
{
    public interface ITareas
    {
        void add(ModTareas modtareas);
        void edit(ModTareas modtareas);
        void delete(int idTareas);
        IEnumerable<ModTareas> GetAll();
        IEnumerable<ModTareas> GetByValue(string value);


    }
}
