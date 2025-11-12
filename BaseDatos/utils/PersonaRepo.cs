using BaseDatos.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BaseDatos.utils
{
    public class PersonaRepo
    {
        private readonly string dbRuta;
        private SQLiteConnection conn;
        public string mensaje { get; set; } = string.Empty;

        public PersonaRepo(string dbRuta)
        {
            this.dbRuta = dbRuta;
        }

        private void Init()
        {
            if (conn is not null) return;
            conn = new SQLiteConnection(dbRuta);
            conn.CreateTable<Persona>();
        }

        // CREATE
        public bool AddNewPerson(string nombre)
        {
            try
            {
                Init();
                if (string.IsNullOrWhiteSpace(nombre))
                    throw new Exception("El nombre es requerido");

                var persona = new Persona { Nombre = nombre.Trim() };
                var res = conn.Insert(persona);
                mensaje = $"Dato ingresado correctamente: {persona.Nombre} (id {persona.Id})";
                return res > 0;
            }
            catch (Exception ex)
            {
                mensaje = "Error: " + ex.Message;
                return false;
            }
        }

        // READ
        public List<Persona> GetAllPerson()
        {
            try
            {
                Init();
                return conn.Table<Persona>().OrderBy(p => p.Id).ToList();
            }
            catch (Exception ex)
            {
                mensaje = "Error: " + ex.Message;
                return new List<Persona>();
            }
        }

        public Persona? GetById(int id)
        {
            try
            {
                Init();
                return conn.Find<Persona>(id);
            }
            catch (Exception ex)
            {
                mensaje = "Error: " + ex.Message;
                return null;
            }
        }

        // UPDATE
        public bool UpdatePerson(Persona p)
        {
            try
            {
                Init();
                if (p is null || p.Id <= 0) throw new Exception("Persona inválida");
                if (string.IsNullOrWhiteSpace(p.Nombre)) throw new Exception("El nombre es requerido");

                var res = conn.Update(p);
                mensaje = $"Actualizado correctamente (id {p.Id})";
                return res > 0;
            }
            catch (Exception ex)
            {
                mensaje = "Error: " + ex.Message;
                return false;
            }
        }

        // DELETE
        public bool DeletePerson(int id)
        {
            try
            {
                Init();
                var res = conn.Delete<Persona>(id);
                mensaje = res > 0 ? $"Eliminado (id {id})" : "No se encontró el registro";
                return res > 0;
            }
            catch (Exception ex)
            {
                mensaje = "Error: " + ex.Message;
                return false;
            }
        }
    }
}
