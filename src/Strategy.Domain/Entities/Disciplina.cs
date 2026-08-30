using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Strategy.Domain.Entities;

[Table("disciplina")]
public class Disciplina
{
    [Key]
    [Column("Id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Column("Nome")]
    [Required]
    [MaxLength(150)]
    public string Nome { get; set; } = string.Empty;

    [Column("Codigo")]
    public string? Codigo { get; set; }

    [Column("ProfessorId")]
    public Guid? ProfessorId { get; set; }

    [ForeignKey("ProfessorId")]
    public virtual Professor? Professor { get; set; }
}