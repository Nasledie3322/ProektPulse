using System.ComponentModel.DataAnnotations;

public class RegisterModel
{
    [Required(ErrorMessage = "UserName обязателен")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email обязателен")]
    [EmailAddress(ErrorMessage = "Email имеет неправильный формат")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "FullName обязателен")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Password обязателен")]
    [MinLength(6, ErrorMessage = "Пароль должен быть минимум 6 символов")]
    [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\W).+$",
        ErrorMessage = "Пароль должен содержать минимум одну строчную, одну заглавную букву и один специальный символ")]
    public string Password { get; set; } = string.Empty;
}