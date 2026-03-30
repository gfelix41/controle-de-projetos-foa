using System.ComponentModel.DataAnnotations;
using academico.Validations;

namespace academico.Models
{
    public enum StatusProjeto
    {
        [Display(Name = "Não Iniciado")]
        NaoIniciado,
        [Display(Name = "Em Andamento")]
        EmAndamento,
        [Display(Name = "Concluído")]
        Concluido,
        [Display(Name = "Cancelado")]
        Cancelado
    }

    public class Projeto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O Nome do projeto é obrigatório.")]
        [StringLength(100, ErrorMessage = "O nome não pode ultrapassar 100 caracteres.")]
        public string Nome { get; set; }

        [Required(ErrorMessage = "A Sigla é obrigatória.")]
        [RegularExpression(@"^\S*$", ErrorMessage = "A sigla não pode conter espaços.")]
        public string Sigla { get; set; }

        [Required(ErrorMessage = "O Ano é obrigatório.")]
        [AnoAtual]
        public int Ano { get; set; }

        [Required(ErrorMessage = "O Status é obrigatório.")]
        public StatusProjeto Status { get; set; }
    }
}
