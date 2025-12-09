using ElectricVehicleManagement.Repositories.MinhNQ.Basic;
using ElectricVehicleManagement.Repositories.MinhNQ.ModelExtensions;
using ElectricVehicleManagement.Repositories.MinhNQ.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElectricVehicleManagement.Repositories.MinhNQ
{
    public class DealersMinhNqRepository : GenericRepository<DealersMinhNq>
    {


        public DealersMinhNqRepository() => _context ??= new DBContext.FA25_PRN232_SE1717_G1_ElectricVehicleManagementContext();
        public DealersMinhNqRepository(DBContext.FA25_PRN232_SE1717_G1_ElectricVehicleManagementContext context) => _context = context;

        public async Task<List<DealersMinhNq>> GetAllAsync()
        {
            var items = await _context.DealersMinhNqs.Include(d => d.ContractMinhNq).ToListAsync();
            return items ?? new List<DealersMinhNq>();
        }

        public async Task<DealersMinhNq?> GetByIdAsync(int id)
        {
            var item = await _context.DealersMinhNqs.Include(d => d.ContractMinhNq).FirstOrDefaultAsync(d => d.DealerMinhNqid == id);
            return item ?? new DealersMinhNq();
        }

        // Override CreateAsync to manually generate ID (since column is not IDENTITY)
        public new async Task<int> CreateAsync(DealersMinhNq entity)
        {
            _context.ChangeTracker.Clear();
            
            // Get max ID and increment by 1
            var maxId = await _context.DealersMinhNqs.AnyAsync() 
                ? await _context.DealersMinhNqs.MaxAsync(d => d.DealerMinhNqid) 
                : 0;
            
            entity.DealerMinhNqid = maxId + 1;
            
            await _context.DealersMinhNqs.AddAsync(entity);
            return await _context.SaveChangesAsync();
        }

        public async Task<List<DealersMinhNq>> SearchAsync(string DealerName, string PhoneNumber, DateTime? ContractDate)
        {
            var items = await _context.DealersMinhNqs
                .Include(d => d.ContractMinhNq)
                .Where(d => (string.IsNullOrEmpty(DealerName) || d.DealerName.Contains(DealerName)) &&
                            (string.IsNullOrEmpty(PhoneNumber) || d.PhoneNumber.Contains(PhoneNumber)) &&
                            (!ContractDate.HasValue || d.ContractDate == ContractDate))
                .ToListAsync();
            return items ?? new List<DealersMinhNq>();
        }

        public async Task<PaginationResult<List<DealersMinhNq>>> SearchWithPagingAsync(DealersMinhNqSearchRequest searchRequest)
        {
            //var contractDateToSearch = searchRequest.contractDate == ;
            var a = await this.SearchAsync(searchRequest.dealerName ?? string.Empty, searchRequest.phoneNumber ?? string.Empty, searchRequest.contractDate);

            var totalItems = a.Count();
            var totalPages = (int)Math.Ceiling((double)totalItems / searchRequest.PageSize.Value);

            a = a.Skip((searchRequest.CurrentPage.Value - 1) * searchRequest.PageSize.Value).Take(searchRequest.PageSize.Value).ToList();

            var result = new PaginationResult<List<DealersMinhNq>>
            {
                TotalItems = totalItems,
                TotalPages = totalPages,
                CurrentPage = searchRequest.CurrentPage.Value,
                PageSize = searchRequest.PageSize.Value,
                Items = a
            };
            return result ?? new PaginationResult<List<DealersMinhNq>>();
        }

    }
}
