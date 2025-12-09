using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElectricVehicleManagement.Repositories.MinhNQ.ModelExtensions
{
    public class SearchRequest
    {
        public int? CurrentPage { get; set; }

        public int? PageSize { get; set; }
    }

    public class DealersMinhNqSearchRequest : SearchRequest
    {
        public string? dealerName { get; set; }
        public string? phoneNumber { get; set; }
        public DateTime? contractDate { get; set; }

    }
}
