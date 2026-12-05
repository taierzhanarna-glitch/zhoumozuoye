using System.ComponentModel.DataAnnotations;

namespace 作业6.Models;

public class Student
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Атыңызды енгізіңіз.")]
    [StringLength(100)]
    [Display(Name = "Аты")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Тегіңізді енгізіңіз.")]
    [StringLength(100)]
    [Display(Name = "Тегі")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Мамандығыңызды енгізіңіз.")]
    [StringLength(150)]
    [Display(Name = "Мамандығы")]
    public string Specialty { get; set; } = string.Empty;

    [StringLength(300)]
    public string? ProfileImagePath { get; set; }
}
