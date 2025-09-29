using CrudPersonasAdonis1.DTOs;
using CrudPersonasAdonis1.Models;

namespace CrudPersonasAdonis1.Services
{
    public interface IStoredProcedureService
    {
        Task<ApiResponse<List<PersonaDTO>>> GetPersonasAsync(string searchString = null, string filtroEstatus = null);
        Task<ApiResponse<PersonaDTO>> GetPersonaByIdAsync(int id);
        Task<ApiResponse<int>> CreatePersonaAsync(CreatePersonaDTO persona);
        Task<ApiResponse> UpdatePersonaAsync(UpdatePersonaDTO persona);
        Task<ApiResponse> DeletePersonaAsync(int id);
        Task<ApiResponse> ActivatePersonaAsync(int id);
    }
}