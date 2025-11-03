using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Homework_03.Models
{
    [Table("ReportDescriptions")]
    public class ReportDescription
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(255)]
        public string FileName { get; set; }

        [StringLength(500)]
        public string Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}