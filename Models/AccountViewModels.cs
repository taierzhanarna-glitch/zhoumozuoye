using System.ComponentModel.DataAnnotations;

namespace 作业6.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "Пайдаланушы атын енгізіңіз.")]
    [Display(Name = "Пайдаланушы аты")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Құпиясөзді енгізіңіз.")]
    [DataType(DataType.Password)]
    [Display(Name = "Құпиясөз")]
    public string Password { get; set; } = string.Empty;
}

public class RegisterViewModel
{
    [Required(ErrorMessage = "Пайдаланушы атын енгізіңіз.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Пайдаланушы аты 3–50 таңбадан тұруы керек.")]
    [Display(Name = "Пайдаланушы аты")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Көрсетілетін атты енгізіңіз.")]
    [StringLength(100)]
    [Display(Name = "显示名称")]
    public string DisplayName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Құпиясөзді енгізіңіз.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Құпиясөз кемінде 8 таңбадан тұруы керек.")]
    [DataType(DataType.Password)]
    [Display(Name = "Құпиясөз")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Құпиясөзді растаңыз.")]
    [Compare(nameof(Password), ErrorMessage = "Енгізілген құпиясөздер сәйкес емес.")]
    [DataType(DataType.Password)]
    [Display(Name = "Құпиясөзді растау")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class ProfileViewModel
{
    [Required(ErrorMessage = "显示名称不能为空。")]
    [StringLength(100)]
    [Display(Name = "Көрсетілетін аты")]
    public string DisplayName { get; set; } = string.Empty;

    [Display(Name = "Пайдаланушы аты")]
    public string Username { get; set; } = string.Empty;
}

public class ChangePasswordViewModel
{
    [Required(ErrorMessage = "Ағымдағы құпиясөзді енгізіңіз.")]
    [DataType(DataType.Password)]
    [Display(Name = "Ағымдағы құпиясөз")]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Жаңа құпиясөзді енгізіңіз.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Жаңа құпиясөз кемінде 8 таңбадан тұруы керек.")]
    [DataType(DataType.Password)]
    [Display(Name = "Жаңа құпиясөз")]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Жаңа құпиясөзді растаңыз.")]
    [Compare(nameof(NewPassword), ErrorMessage = "Жаңа құпиясөздер сәйкес емес.")]
    [DataType(DataType.Password)]
    [Display(Name = "Жаңа құпиясөзді растау")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
