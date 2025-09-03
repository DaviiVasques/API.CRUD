using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using API.CRUD.Estudantes;
using AutoMapper;

namespace API.CRUD.AutoMapperProfiles
{
    public class EstudanteProfile : Profile
    {
        public EstudanteProfile()
        {
            /*CreateMap<Estudante, EstudantesDTO>();
            "Quando eu tiver um Estudante(Origem), quero que o 
            AutoMapper crie um EstudantesDTO(Destino)*/
            CreateMap<Estudante, EstudantesDTO>();

            /*CreateMap<AddEstudantesRequest, Estudante>().ConvertUsing(...)
            "Quando eu receber um AddEstudantesRequest(Origem), quero que você crie um 
            Estudante(Destino), usando essa lógica aqui..."*/
            CreateMap<AddEstudantesRequest, Estudante>().ConvertUsing(request =>
            new Estudante(request.Nome.ToLower().Trim(), request.Curso.ToLower().Trim()));

            /*3. CreateMap<UpdateEstudanteRequest, Estudante>();
            "Quando eu tiver um UpdateEstudanteRequest (Origem), quero que você 
            crie um Estudante (Destino)."*/
            CreateMap<UpdateEstudanteRequest, Estudante>();
        }
    }
}