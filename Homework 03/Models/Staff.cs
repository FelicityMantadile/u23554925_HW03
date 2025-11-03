using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Homework_03.Models
{
    [Table("staffs", Schema = "sales")]
    public class Staff
    {
        [Key]
        [Column("staff_id")]
        public int StaffId { get; set; }

        [Column("first_name")]
        public string FirstName { get; set; }

        [Column("last_name")]
        public string LastName { get; set; }

        [Column("email")]
        public string Email { get; set; }

        [Column("phone")]
        public string Phone { get; set; }

        
        [Column("active")]
        public byte ActiveByte { get; set; }

        [NotMapped]
        public bool Active
        {
            get => ActiveByte == 1;
            set => ActiveByte = (byte)(value ? 1 : 0);
        }

        [Column("store_id")]
        public int StoreId { get; set; }

        [Column("manager_id")]
        public int? ManagerId { get; set; }

        [ForeignKey("StoreId")]
        public virtual Store Store { get; set; }

        [ForeignKey("ManagerId")]
        public virtual Staff Manager { get; set; }

        public virtual ICollection<Order> Orders { get; set; }
    }
}
