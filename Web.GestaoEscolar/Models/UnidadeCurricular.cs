using System.ComponentModel.DataAnnotations;

namespace GestaoEscolar;

public class UnidadeCurricular
{

    public int Id {get; set;}
    [Required(ErrorMessage = "o campo nome é obrigatório")]
    [StringLength(100, ErrorMessage = "o nome deve ter no máximo 100 caracteres")]
    [MinLength(3, ErrorMessage = "o nome deve ter no mínimo 3 caracteres")]
    public string? Nome {get; set;}
    
    [Required(ErrorMessage = "o campo carga horária é obrigatório")]
    [Display(Name = "Carga Horária")]
    [Range(1,400, ErrorMessage = "a carga horária deve ter entre 1 e 400 horas")]
    public int? CargaHoraria {get; set;}

    [Required(ErrorMessage = "o campo sigla é obrigatório")]
    [MaxLength(100, ErrorMessage = "a sigla deve ter no máximo 10 caracteres")]
    [MinLength(3, ErrorMessage = "a sigla deve ter no mínimo 3 caracteres")]
    public string? Sigla {get; set;}
}
