using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RealEstate.Infrastructure.Models;

namespace RealEstate.Infrastructure.Repositories
{
    public interface IPropertyRepository
    {
        Task<IEnumerable<Property>> GetAsync(PropertyFilter filter);
        Task<Property?> GetByIdAsync(string id);
        Task CreateAsync(Property property);
        Task UpdateAsync(Property property);
        Task DeleteAsync(string id);
    }
}

