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
                var pesquisaEstudantes = await context.
                Estudantes.Where(e => e.Ativo)
                .Select(e => new EstudantesDTO(e.Id, e.Nome, e.Curso))
                .ToListAsync();

                if (pesquisaEstudantes.Count == 0)
                    return Results.NotFound("Nenhum usuario encontrado");

                return Results.Ok(pesquisaEstudantes);
            });

            RotasEstudantes.MapGet("/{nome}", async (string nome, AppDbContext context) =>
            {

                var pesquisaEstudantes = await context.Estudantes
                .Where(e => e.Nome.ToLower() == nome.ToLower())
                .Select(e => new EstudantesDTO(e.Id, e.Nome, e.Curso))
                .FirstOrDefaultAsync();
                

                if (pesquisaEstudantes == null) 
                    return Results.NotFound("Nenhum usuario encontrado");

                return Results.Ok(pesquisaEstudantes);
            });

            RotasEstudantes.MapPost("", async (AddEstudantesRequest request, AppDbContext context) =>
            {

                var nomeNormalizado = request.Nome.ToLower().Trim();
                var cursoNormalizado = request.Curso.ToLower().Trim();

                var nomeDuplicado = await context.Estudantes.AnyAsync(estudante => estudante.Nome.ToLower() == nomeNormalizado);


                if (nomeDuplicado)
                    return Results.Conflict("O nome inserido já existe");

                var AdicionarEstudate = new Estudante(nomeNormalizado, cursoNormalizado);

                await context.Estudantes.AddAsync(AdicionarEstudate);
                await context.SaveChangesAsync();

                var estudanteRetorno = new EstudantesDTO(AdicionarEstudate.Id, AdicionarEstudate.Nome, AdicionarEstudate.Curso);

                return Results.Ok(estudanteRetorno);
            });

            RotasEstudantes.MapDelete("/{id}", async (int id, AppDbContext context) =>
            {
                var deletarAluno = await context.Estudantes.FindAsync(id);

                if (deletarAluno == null)
                    return Results.NotFound("O id informado do aluno não foi encontrado!");

                deletarAluno.DesativarEstudante();
                await context.SaveChangesAsync();

                return Results.Ok($"O aluno {deletarAluno.Nome} foi desativado com sucesso!");
            });


            RotasEstudantes.MapPut("{id:int}", async (int id,UpdateEstudanteRequest request, AppDbContext context) =>
            {
                var AtualizarEstudante = await context.Estudantes.SingleOrDefaultAsync(estudante => estudante.Id == id);

                if (AtualizarEstudante == null)
                    return Results.NotFound(" O aluno a ser atualizado não foi encontrado!");
                
                AtualizarEstudante.SetNome(request.Nome);
                AtualizarEstudante.SetCurso(request.Curso);

                await context.SaveChangesAsync();

                var EstudantesDTO = new EstudantesDTO(AtualizarEstudante.Id, AtualizarEstudante.Nome, AtualizarEstudante.Curso);

                return Results.Ok($"Estudante Atualizado com Sucesso!{EstudantesDTO.Nome}");
            });
        }   
    }
} 