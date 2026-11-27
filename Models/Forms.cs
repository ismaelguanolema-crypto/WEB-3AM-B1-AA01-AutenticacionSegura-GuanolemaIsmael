using System.ComponentModel.DataAnnotations;
namespace AutoShield.Models;
public class RegisterForm {
    [Required(ErrorMessage="Escribe tu nombre."), StringLength(100, MinimumLength=3), Display(Name="Nombre completo")] public string FullName {get;set;} = "";
    [Required, EmailAddress, StringLength(256), Display(Name="Correo electrónico")] public string Email {get;set;} = "";
    [Required, StringLength(128, MinimumLength=10), DataType(DataType.Password), Display(Name="Contraseña")] public string Password {get;set;} = "";
    [Required, Compare(nameof(Password), ErrorMessage="Las contraseñas no coinciden."), DataType(DataType.Password), Display(Name="Confirmar contraseña")] public string ConfirmPassword {get;set;} = "";
}
public class LoginForm {
    [Required, EmailAddress, StringLength(256), Display(Name="Correo electrónico")] public string Email {get;set;} = "";
    [Required, StringLength(128), DataType(DataType.Password), Display(Name="Contraseña")] public string Password {get;set;} = "";
    [Display(Name="Recordarme durante 8 horas")] public bool RememberMe {get;set;}
}
public class ForgotForm {
    [Required, EmailAddress, StringLength(256), Display(Name="Correo electrónico")] public string Email {get;set;} = "";
}
public class ResetForm {
    [Required] public string UserId {get;set;} = "";
    [Required, StringLength(4096)] public string Token {get;set;} = "";
    [Required, StringLength(128, MinimumLength=10), DataType(DataType.Password), Display(Name="Nueva contraseña")] public string Password {get;set;} = "";
    [Required, Compare(nameof(Password), ErrorMessage="Las contraseñas no coinciden."), DataType(DataType.Password), Display(Name="Confirmar contraseña")] public string ConfirmPassword {get;set;} = "";
}
public class ChangeForm : ResetPasswordFields {
    [Required, StringLength(128), DataType(DataType.Password), Display(Name="Contraseña actual")] public string CurrentPassword {get;set;} = "";
}
public class ResetPasswordFields {
    [Required, StringLength(128, MinimumLength=10), DataType(DataType.Password), Display(Name="Nueva contraseña")] public string Password {get;set;} = "";
    [Required, Compare(nameof(Password), ErrorMessage="Las contraseñas no coinciden."), DataType(DataType.Password), Display(Name="Confirmar contraseña")] public string ConfirmPassword {get;set;} = "";
}
public record UserRow(string Id, string Name, string Email, string Role, bool Enabled, bool Locked);
public record AdminDashboard(List<UserRow> Users, List<SecurityEvent> Events);
public record PersonalPanel(AppUser User, List<SecurityEvent> Events);
