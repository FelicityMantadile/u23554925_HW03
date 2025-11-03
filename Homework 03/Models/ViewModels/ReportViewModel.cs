using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Homework_03.Models.ViewModels
{
	public class ReportViewModel
	{
		
			// For sales report: product name and total quantity sold
			public List<ProductSalesData> ProductSales { get; set; }

			// For customer ranking report
			public List<CustomerRankingData> CustomerRankings { get; set; }

			// For staff ranking report
			public List<StaffRankingData> StaffRankings { get; set; }

			// For store ranking report
			public List<StoreRankingData> StoreRankings { get; set; }

			// For archive listing
			public List<string> ArchivedReports { get; set; }

			// Optional: description for saved report (bonus feature)
			public string ReportDescription { get; set; }
		}

		public class ProductSalesData
		{
			public string ProductName { get; set; }
			public int QuantitySold { get; set; }
		}

		public class CustomerRankingData
		{
			public string CustomerName { get; set; }
			public int TotalOrders { get; set; }
		}

		public class StaffRankingData
		{
			public string StaffName { get; set; }
			public int ProductsSold { get; set; }
		}

		public class StoreRankingData
		{
			public string StoreName { get; set; }
			public int ProductsSold { get; set; }
		}
	}

