using System.ComponentModel.DataAnnotations;

namespace CrudPersonasAdonis1.DTOs
{
    public class PersonaDTO
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombres { get; set; }

        [Required(ErrorMessage = "El apellido paterno es obligatorio")]
        public string ApellidoP { get; set; }

        [Required(ErrorMessage = "El apellido materno es obligatorio")]
        public string ApellidoM { get; set; }

        [Required(ErrorMessage = "La dirección es obligatoria")]
        public string Direccion { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        public string Telefono { get; set; }

        public int Estatus { get; set; } = 1;

        public string NombreCompleto => $"{Nombres} {ApellidoP} {ApellidoM}";
    }

    public class CreatePersonaDTO
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombres { get; set; }

        [Required(ErrorMessage = "El apellido paterno es obligatorio")]
        public string ApellidoP { get; set; }

        [Required(ErrorMessage = "El apellido materno es obligatorio")]
        public string ApellidoM { get; set; }

        [Required(ErrorMessage = "La dirección es obligatoria")]
        public string Direccion { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        public string Telefono { get; set; }
    }

    public class UpdatePersonaDTO
    {
        [Required]
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombres { get; set; }

        [Required(ErrorMessage = "El apellido paterno es obligatorio")]
        public string ApellidoP { get; set; }

        [Required(ErrorMessage = "El apellido materno es obligatorio")]
        public string ApellidoM { get; set; }

        [Required(ErrorMessage = "La dirección es obligatoria")]
        public string Direccion { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio")]
        public string Telefono { get; set; }

        public int Estatus { get; set; }
    }
}