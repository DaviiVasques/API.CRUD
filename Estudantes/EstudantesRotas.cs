using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using API.CRUD.Data;
using Microsoft.EntityFrameworkCore;

namespace API.CRUD.Estudantes
{
    public static class EstudantesRotas
    {
        public static void AddEstudantesRotas(this WebApplication app)
        {
            var RotasEstudantes = app.MapGroup("estudantes");

            RotasEstudantes.MapGet("", async (AppDbContext context) =>
            {
                var pesquisaEstudantes = await context.Estudantes.ToListAsync();

                if (pesquisaEstudantes.Count == 0)
                    return Results.NotFound("Nenhum usuario encontrado");

                return Results.Ok(pesquisaEstudantes);
            });

            RotasEstudantes.MapGet("{nome}", async (string nome,AppDbContext context) =>
            {
                nome = nome.Trim();

                var pesquisaEstudantes = await context.Estudantes.FirstOrDefaultAsync(estudante => estudante.Nome.ToLower() == nome.ToLower());

                if (pesquisaEstudantes == null)
                    return Results.NotFound("Nenhum usuario encontrado");

                return Results.Ok(pesquisaEstudantes);
            });

            RotasEstudantes.MapPost("", async (AddEstudantesRequest request, AppDbContext context) =>
            {

                var nomeNormalizado = request.Nome.ToLower().Trim();
                var cursoNormalizado = request.Curso.ToLower().Trim();

                var nomeDuplicado = await context.Estudantes.AnyAsync(estudante => estudante.Nome.ToLower() == nomeNormalizado);
                var cursoDuplicado = await context.Estudantes.AnyAsync(estudante => estudante.Curso.ToLower().Trim() == cursoNormalizado);


                if (nomeDuplicado)
                    return Results.Conflict("O nome inserido já existe");

                if (cursoDuplicado)
                    return Results.Conflict("O curso inserido já existe");

                var AdicionarEstudate = new Estudante(request.Nome, request.Curso);
                
                await context.Estudantes.AddAsync(AdicionarEstudate);
                await context.SaveChangesAsync();

                return Results.Created($"/estudantes/{AdicionarEstudate.Nome}", AdicionarEstudate);
            });

            RotasEstudantes.MapDelete("{nome}", async (string nome, AppDbContext context) =>
            {
                var deletarAluno = await context.Estudantes.FirstOrDefaultAsync(estudante => estudante.Nome == nome);

                if (deletarAluno == null)
                    return Results.NotFound("O nome informado do aluno não foi encontrado!");
                
                context.Estudantes.Remove(deletarAluno);
                await context.SaveChangesAsync();

                return Results.Ok($"O aluno {nome} foi deletado com sucesso!");
            });
        }
        
    }
}