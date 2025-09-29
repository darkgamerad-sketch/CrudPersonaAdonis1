using System.Data;
using System.Data.SqlClient;
using CrudPersonasAdonis1.DTOs;
using CrudPersonasAdonis1.Models;

namespace CrudPersonasAdonis1.Services
{
    public class StoredProcedureService : IStoredProcedureService
    {
        private readonly string _connectionString;

        public StoredProcedureService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<ApiResponse<List<PersonaDTO>>> GetPersonasAsync(string searchString = null, string filtroEstatus = null)
        {
            var personas = new List<PersonaDTO>();

            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_GetPersonas", connection);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@SearchString", (object)searchString ?? DBNull.Value);
                command.Parameters.AddWithValue("@FiltroEstatus", (object)filtroEstatus ?? DBNull.Value);

                await connection.OpenAsync();

                using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    personas.Add(new PersonaDTO
                    {
                        Id = reader.GetInt32("Id"),
                        Nombres = reader.GetString("Nombres"),
                        ApellidoP = reader.GetString("ApellidoP"),
                        ApellidoM = reader.GetString("ApellidoM"),
                        Direccion = reader.GetString("Direccion"),
                        Telefono = reader.GetString("Telefono"),
                        Estatus = reader.GetInt32("Estatus")
                    });
                }

                return new ApiResponse<List<PersonaDTO>>
                {
                    Success = true,
                    Data = personas
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<List<PersonaDTO>>
                {
                    Success = false,
                    Message = $"Error al obtener personas: {ex.Message}"
                };
            }
        }

        public async Task<ApiResponse<PersonaDTO>> GetPersonaByIdAsync(int id)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_GetPersonaById", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@Id", id);

                await connection.OpenAsync();

                using var reader = await command.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    var persona = new PersonaDTO
                    {
                        Id = reader.GetInt32("Id"),
                        Nombres = reader.GetString("Nombres"),
                        ApellidoP = reader.GetString("ApellidoP"),
                        ApellidoM = reader.GetString("ApellidoM"),
                        Direccion = reader.GetString("Direccion"),
                        Telefono = reader.GetString("Telefono"),
                        Estatus = reader.GetInt32("Estatus")
                    };

                    return new ApiResponse<PersonaDTO>
                    {
                        Success = true,
                        Data = persona
                    };
                }

                return new ApiResponse<PersonaDTO>
                {
                    Success = false,
                    Message = "Persona no encontrada"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<PersonaDTO>
                {
                    Success = false,
                    Message = $"Error al obtener persona: {ex.Message}"
                };
            }
        }

        public async Task<ApiResponse<int>> CreatePersonaAsync(CreatePersonaDTO persona)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_CreatePersona", connection);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@Nombres", persona.Nombres);
                command.Parameters.AddWithValue("@ApellidoP", persona.ApellidoP);
                command.Parameters.AddWithValue("@ApellidoM", persona.ApellidoM);
                command.Parameters.AddWithValue("@Direccion", persona.Direccion);
                command.Parameters.AddWithValue("@Telefono", persona.Telefono);

                var outputParam = new SqlParameter("@NewId", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                command.Parameters.Add(outputParam);

                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();

                var newId = (int)outputParam.Value;

                return new ApiResponse<int>
                {
                    Success = true,
                    Data = newId,
                    Message = "Persona creada exitosamente"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse<int>
                {
                    Success = false,
                    Message = $"Error al crear persona: {ex.Message}"
                };
            }
        }

        public async Task<ApiResponse> UpdatePersonaAsync(UpdatePersonaDTO persona)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_UpdatePersona", connection);
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.AddWithValue("@Id", persona.Id);
                command.Parameters.AddWithValue("@Nombres", persona.Nombres);
                command.Parameters.AddWithValue("@ApellidoP", persona.ApellidoP);
                command.Parameters.AddWithValue("@ApellidoM", persona.ApellidoM);
                command.Parameters.AddWithValue("@Direccion", persona.Direccion);
                command.Parameters.AddWithValue("@Telefono", persona.Telefono);
                command.Parameters.AddWithValue("@Estatus", persona.Estatus);

                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();

                return new ApiResponse
                {
                    Success = true,
                    Message = "Persona actualizada exitosamente"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse
                {
                    Success = false,
                    Message = $"Error al actualizar persona: {ex.Message}"
                };
            }
        }

        public async Task<ApiResponse> DeletePersonaAsync(int id)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_DeletePersona", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@Id", id);

                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();

                return new ApiResponse
                {
                    Success = true,
                    Message = "Persona desactivada exitosamente"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse
                {
                    Success = false,
                    Message = $"Error al desactivar persona: {ex.Message}"
                };
            }
        }

        public async Task<ApiResponse> ActivatePersonaAsync(int id)
        {
            try
            {
                using var connection = new SqlConnection(_connectionString);
                using var command = new SqlCommand("sp_ActivatePersona", connection);
                command.CommandType = CommandType.StoredProcedure;
                command.Parameters.AddWithValue("@Id", id);

                await connection.OpenAsync();
                await command.ExecuteNonQueryAsync();

                return new ApiResponse
                {
                    Success = true,
                    Message = "Persona activada exitosamente"
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse
                {
                    Success = false,
                    Message = $"Error al activar persona: {ex.Message}"
                };
            }
        }
    }
}