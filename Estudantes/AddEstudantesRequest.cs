using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API.CRUD.Estudantes
{
    public record AddEstudantesRequest(string Nome, string Curso);
}