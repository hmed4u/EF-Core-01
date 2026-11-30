using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace EF_Core_01.Models
{
    [Table("Authors")]
    public class Author
    {
        [Key]
        public int AuthorCode { get; set; }

        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; } = null!;

        [Required]
        [MaxLength(50)]
        public string LastName { get; set; } = null!;

        [Required]
        [StringLength(100)]
        public string Email { get; set; } = null!;

        [MaxLength(500)]
        public string? Biography { get; set; }

        [Column("BirthDate", TypeName = "date")]
        public DateTime DateOfBirth { get; set; }

        [NotMapped]
        public string FullName => $"{FirstName} {LastName}";

        public List<Book> Books { get; set; } = new();
    }
}
