using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Homework_03.Models
{
    [Table("orders", Schema = "sales")]
    public class Order
    {
        [Key]
        [Column("order_id")]
        public int OrderId { get; set; }

        [Column("customer_id")]
        public int CustomerId { get; set; }

        [Column("order_status")]
        public int OrderStatus { get; set; }

        [Column("order_date")]
        public DateTime OrderDate { get; set; }

        [Column("required_date")]
        public DateTime? RequiredDate { get; set; }

        [Column("shipped_date")]
        public DateTime? ShippedDate { get; set; }

        [Column("store_id")]
        public int StoreId { get; set; }

        [Column("staff_id")]
        public int StaffId { get; set; }

        // Navigation
        public virtual Customer Customer { get; set; }
        public virtual Store Store { get; set; }
        public virtual Staff Staff { get; set; }
        public virtual ICollection<OrderItem> OrderItems { get; set; }
    }
}