using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Strategy.Domain.Entities;

[Table("aluno")]
public class Aluno
{
    [Key]
    [Column("Id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Column("Nome")]
    [Required]
    [MaxLength(100)]
    public required string Nome { get; set; }

    [Column("Matrícula")]
    public required int Matricula { get; set; }
}