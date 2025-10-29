using System;
using System.ComponentModel.DataAnnotations.Schema;

[Table("pomiary")]
public class Pomiary
{
    [Column("id")]
    public Guid Id { get; set; }

    [Column("idmaszyny")]
    public Guid IdMaszyny { get; set; }

    [Column("ruchlancuchanasekunde")]
    public double RuchLancuchaNaSekunde { get; set; }

    [Column("numerartykulu")]
    public string NumerArtykulu { get; set; }

    [Column("status")]
    public string Status { get; set; }

    [Column("czaspomiaru")]
    public DateTime CzasPomiaru { get; set; }
}