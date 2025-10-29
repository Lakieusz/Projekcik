
using System;

namespace BlazorMonitoring.Models
{

    using System.ComponentModel.DataAnnotations.Schema;

    [Table("maszyny")]
    public class Maszyna
    {

        [Column("id")]
        public Guid Id { get; set; }

        [Column("nazwa")]
        public string Nazwa { get; set; }

    }

}
