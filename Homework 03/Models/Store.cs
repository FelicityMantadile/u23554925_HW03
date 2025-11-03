using DocumentFormat.OpenXml.Drawing.Charts;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Homework_03.Models
{
    [Table("stores", Schema = "sales")]
    public class Store
    {
        [Key]
        [Column("store_id")]
        public int StoreId { get; set; }

        [Required, StringLength(255)]
        [Column("store_name")]
        public string StoreName { get; set; }

        [StringLength(255)]
        [Column("email")]
        public string Email { get; set; }

        [StringLength(25)]
        [Column("phone")]
        public string Phone { get; set; }

        [StringLength(255)]
        [Column("street")]
        public string Street { get; set; }

        [StringLength(50)]
        [Column("city")]
        public string City { get; set; }

        [StringLength(25)]
        [Column("state")]
        public string State { get; set; }

        [StringLength(5)]
        [Column("zip_code")]
        public string ZipCode { get; set; }

        // Navigation
        public virtual ICollection<Staff> StaffMembers { get; set; }
        public virtual ICollection<Order> Orders { get; set; }
        public virtual ICollection<Stock> Stocks { get; set; }
    }
}