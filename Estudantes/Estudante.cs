using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API.CRUD.Estudantes
{
    public class Estudante
    {
        public int Id { get; private set; }
        public string Nome { get; private set; }
        public string Curso { get; private set; }
        public bool Ativo { get; private set; }

        public Estudante(string nome, string curso)
        {
            Nome = nome;
            Curso = curso;
            Ativo = true;
        }

        public void SetNome(string nome)
        {
            Nome = nome;
        }

        public void SetCurso(string curso)
        {
            Curso = curso;
        }

        public void DesativarEstudante()
        {
            Ativo = false;
        }
    }
}