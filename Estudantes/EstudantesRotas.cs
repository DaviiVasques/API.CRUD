using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using API.CRUD.Data;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace API.CRUD.Estudantes
{
    public static class EstudantesRotas
    {
        public static void AddEstudantesRotas(this WebApplication app)
        {
            var RotasEstudantes = app.MapGroup("estudantes");

            RotasEstudantes.MapGet("", async (AppDbContext context, IMapper mapper) =>
            {
                var pesquisaEstudantes = await context.
                Estudantes.Where(e => e.Ativo)
                .ToListAsync();

                if (pesquisaEstudantes.Count == 0)
                    return Results.NotFound("Nenhum usuario encontrado");

                var EstudantesDTO = mapper.Map<List<EstudantesDTO>>(pesquisaEstudantes);

                return Results.Ok(EstudantesDTO);
            });

            RotasEstudantes.MapGet("/{nome}", async (string nome, AppDbContext context, IMapper mapper) =>
            {

                var pesquisaEstudantes = await context.Estudantes
                .Where(e => e.Nome.ToLower() == nome.ToLower())
                .FirstOrDefaultAsync();


                if (pesquisaEstudantes == null)
                    return Results.NotFound("Nenhum usuario encontrado");

                var EstudantesDTO = mapper.Map<EstudantesDTO>(pesquisaEstudantes);

                return Results.Ok(EstudantesDTO);
            });

            RotasEstudantes.MapPost("", async (AddEstudantesRequest request, AppDbContext context, IMapper mapper) =>
            {

                var nomeNormalizado = request.Nome.ToLower().Trim();
                var cursoNormalizado = request.Curso.ToLower().Trim();

                var nomeDuplicado = await context.Estudantes.AnyAsync(estudante => estudante.Nome.ToLower() == nomeNormalizado);


                if (nomeDuplicado)
                    return Results.Conflict("O nome inserido já existe");

                /*Dica para nunca esquecer:
                Map<QUERO>(TENHO)
                Leia assim: "Quero um Estudante(Pode ser chamado de destino) a partir 
                do que tenho (request(Pode ser chamado de origem))"*/
                var estudante = mapper.Map<Estudante>(request);

                await context.Estudantes.AddAsync(estudante);
                await context.SaveChangesAsync();

                /*Map<QUERO>(TENHO)
                Leia assim: "Quero um EstudanteDTO(Pode ser chamado de destino)
                a partir do que tenho (estudante(Pode ser chamado de origem))"*/
                var estudanteRetorno = mapper.Map<EstudantesDTO>(estudante);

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


            RotasEstudantes.MapPut("{id:int}", async (int id, UpdateEstudanteRequest request, AppDbContext context, IMapper mapper) =>
            {
                var AtualizarEstudante = await context.Estudantes.FindAsync(id);
                if (AtualizarEstudante == null)
                    return Results.NotFound(" O aluno a ser atualizado não foi encontrado!");

                /*"Pegue os campos preenchidos no formulário (request) 
                e atualize a ficha do aluno (estudante) com esses novos dados."*/
                mapper.Map(request, AtualizarEstudante);

                await context.SaveChangesAsync();

                var EstudantesDTO = mapper.Map<UpdateEstudanteRequest>(AtualizarEstudante);
                return Results.Ok($"Estudante Atualizado com Sucesso!{EstudantesDTO.Nome}");
            });
        }
    }
}