using System;
using System.Collections.Generic;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using proyecto_poo.Modelos;


namespace proyecto_poo.Repositorios
{
    public class BDTareas : BaseRepo, ITareas
    {
        public BDTareas(string connectionString)
        {
            this.connectionString = connectionString;
        }


        public void add(ModTareas modtareas)
        {
            throw new NotImplementedException();
        }

        public void delete(int idTareas)
        {
            throw new NotImplementedException();
        }

        public void edit(ModTareas modtareas)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<ModTareas> GetAll()
        {
            throw new NotImplementedException();
        }

        public IEnumerable<ModTareas> GetByValue(string value)
        {
            throw new NotImplementedException();
        }
    }
}
