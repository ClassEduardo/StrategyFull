using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Strategy.Domain.Entities;

[Table("professor")]
public class Professor
{
    [Key]
    [Column("Id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Column("Nome")]
    [MaxLength(100)]
    public string? Nome { get; set; }

    [Column("Email")]
    [Required]
    [MaxLength(200)]
    public string Email { get; set; } = string.Empty;

    public virtual ICollection<Disciplina> Disciplinas { get; set; } = [];
}