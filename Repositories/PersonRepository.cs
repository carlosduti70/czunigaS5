using czunigaS5.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace czunigaS5.Repositories
{
    public class PersonRepository
    {
        string _dbPath;
        private SQLiteConnection _conn;
        public string Status { get; set; }

        public PersonRepository(string dbPath)
        {
            _dbPath = dbPath;
        }

        private void Init()
        {
            if (_conn is not null)
                return;

            _conn = new(_dbPath);
            _conn.CreateTable<Persona>();
        }

        public void AddNewPerson(string name)
        {
            int result = 0;
            try
            {
                Init();
                if (String.IsNullOrEmpty(name))
                    throw new Exception("El nombre es requerido");
                Persona person = new() { Name = name };
                result = _conn.Insert(person);
                Status = string.Format("Dato ingresado correctamente");
            }
            catch (Exception ex)
            {
                Status = string.Format("Error " + ex.Message);
            }
        }

        public List<Persona> GetAllPersons()
        {
            try
            {
                Init();
                return _conn.Table<Persona>().ToList();
            }
            catch (Exception ex)
            {
                Status = string.Format("Error " + ex.Message);
            }

            return new List<Persona>();
        }

        public void DeletePerson(Persona person)
        {
            try
            {
                Init();
                if (person == null)
                    throw new Exception("Persona no válida");

                int result = _conn.Delete(person);
                Status = string.Format("Dato eliminado correctamente");
            }
            catch (Exception ex)
            {
                Status = string.Format("Error al eliminar: " + ex.Message);
            }
        }

        public void UpdatePerson(Persona person)
        {
            try
            {
                Init();
                if (person == null)
                    throw new Exception("Persona no válida");
                int result = _conn.Update(person);
                Status = string.Format("Dato actualizado correctamente");
            }
            catch (Exception ex)
            {
                Status = string.Format("Error al actualizar: " + ex.Message);
            }
        }
    }

}
