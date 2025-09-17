using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using SpreeXp.API.Models.Domain;
using SpreeXp.API.Models.DTO;
using SpreeXp.API.Repositories;

namespace SpreeXp.API.Business.Interfaces
{
    public interface IClassPersonService
    {
        Task<List<ClassPersonDto>> GetAllAsync();
        Task<ClassPersonDto> CreateClassPerson(ClassPersonDto ClassModel);
         Task<ClassPersonDto> GetById(int id);
         Task<ClassPersonDto> UpdateClass(ClassPersonDto updateClassModel);
         Task<ClassPersonDto> AddPersonToClass(int personId, int classId);
         Task<bool> RemovePersonFromClass(int personId, int classId);
    }
}

