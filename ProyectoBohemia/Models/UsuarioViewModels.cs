using System.ComponentModel.DataAnnotations;

namespace ProyectoBohemia.Models;

public class UsuarioListadoViewModel
{
    public int EmpleadoID { get; set; }
    public int PersonaID { get; set; }
    public string? IdentityUserId { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telefono { get; set; }
    public string? Dni { get; set; }
    public string Rol { get; set; } = string.Empty;
    public int? LocalID { get; set; }
    public string LocalNombre { get; set; } = "-";
    public bool Activo { get; set; }
    public DateTime FechaAlta { get; set; }
}

public class CrearUsuarioViewModel
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(80)]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El apellido es obligatorio.")]
    [StringLength(80)]
    public string Apellido { get; set; } = string.Empty;

    [Required(ErrorMessage = "El email es obligatorio.")]
    [EmailAddress(ErrorMessage = "Ingresá un email válido.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Confirmá la contraseña.")]
    [DataType(DataType.Password)]
    [Compare("Password", ErrorMessage = "Las contraseñas no coinciden.")]
    [Display(Name = "Confirmar contraseña")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [StringLength(30)]
    public string? Telefono { get; set; }

    [StringLength(20)]
    public string? Dni { get; set; }

    [StringLength(150)]
    public string? Domicilio { get; set; }

    [StringLength(100)]
    public string? Localidad { get; set; }

    [Required(ErrorMessage = "Seleccioná un rol.")]
    public string Rol { get; set; } = Roles.Empleado;

    [Display(Name = "Local")]
    public int? LocalID { get; set; }
}

public class EditarUsuarioViewModel
{
    public int EmpleadoID { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(80)]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El apellido es obligatorio.")]
    [StringLength(80)]
    public string Apellido { get; set; } = string.Empty;

    [Required(ErrorMessage = "El email es obligatorio.")]
    [EmailAddress(ErrorMessage = "Ingresá un email válido.")]
    public string Email { get; set; } = string.Empty;

    [DataType(DataType.Password)]
    public string? Password { get; set; }

    [DataType(DataType.Password)]
    public string? ConfirmPassword { get; set; }

    [StringLength(30)]
    public string? Telefono { get; set; }

    [StringLength(20)]
    public string? Dni { get; set; }

    [StringLength(150)]
    public string? Domicilio { get; set; }

    [StringLength(100)]
    public string? Localidad { get; set; }

    [Required(ErrorMessage = "Seleccioná un rol.")]
    public string Rol { get; set; } = Roles.Empleado;

    [Display(Name = "Local")]
    public int? LocalID { get; set; }
}
