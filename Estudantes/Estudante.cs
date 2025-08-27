using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API.CRUD.Estudantes
{
    public class Estudante
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Curso { get; set; }
        public bool Ativo { get; set; }

        public Estudante(string nome, string curso)
        {
            Nome = nome;
            Curso = curso;
            Ativo = true;
        }
    }
}