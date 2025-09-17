/*
using AutoMapper;
using SpreeXp.API.Data;
using SpreeXp.API.Models.DTO;
using SpreeXp.API.Repositories;
using SpreeXp.Business.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SpreeXp.Business.Services
{

internal class PersonService : IPersonService
{
    private readonly SpreeXpDbContext dbContext;
    private readonly IPersonRepository personRepository;
    private readonly IMapper mapper;



    public async Task<List<PersonDto>> GetAllAsync()
    {

        var pList = await personRepository.GetAllAsync();

        return mapper.Map<List<PersonDto>>(pList);
    }
}
}
*/