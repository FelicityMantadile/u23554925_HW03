using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using PagedList;
using Homework_03.Models;
using System.Data.Entity;


namespace Homework_03.Models.ViewModels
{
    public class HomeViewModel
    {
        // Lists
        public IPagedList<Models.Customer> Customers { get; set; }
        public IPagedList<Models.Staff> Staff { get; set; }
        public IPagedList<Models.Product> Products { get; set; }

        // Filters (Products)
        public int? BrandId { get; set; }
        public int? CategoryId { get; set; }

        // Dropdown data
        public IEnumerable<Models.Brand> Brands { get; set; }
        public IEnumerable<Models.Category> Categories { get; set; }

        // For Report page binding convenience
        public string ReportType { get; set; }
        public IEnumerable<string> ArchivedDocuments { get; set; }
    }

    public class MaintainViewModel
    {
        // Customers, Staff, and Products lists with pagination
        public IPagedList<Customer> Customers { get; set; }
        public IPagedList<Staff> Staff { get; set; }
        public IPagedList<Product> Products { get; set; }
    }

    public class PopularProductReport
    {
        public string ProductName { get; set; }
        public int OrderCount { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class SalesFrequencyReport
    {
        public DateTime OrderDate { get; set; }
        public int TotalOrders { get; set; }
        public int TotalQuantity { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class CustomerRankingReport
    {
        public string CustomerName { get; set; }
        public string Email { get; set; }
        public int TotalOrders { get; set; }
        public int TotalQuantity { get; set; }
        public decimal TotalSpent { get; set; }
    }

    public class ReportVM
    {
        public string ReportType { get; set; }
        public IEnumerable<PopularProductReport> PopularProducts { get; set; }
        public IEnumerable<SalesFrequencyReport> SalesFrequency { get; set; }
        public IEnumerable<CustomerRankingReport> CustomerRanking { get; set; }
        public IEnumerable<string> ArchivedDocuments { get; set; }
          public IEnumerable<ReportArchiveItem> ArchiveWithMeta { get; set; }

        // For description bonus
        public string FileName { get; set; }
        public string Description { get; set; }
        //public IEnumerable<(string File, string Description, DateTime CreatedAt)> ArchiveWithMeta { get; set; }

    }

    public class ReportArchiveItem
    {
        public string FileName { get; set; }
        public string Description { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}