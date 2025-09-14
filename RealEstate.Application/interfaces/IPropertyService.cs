using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using RealEstate.Application.DTOs;

namespace RealEstate.Application.Interfaces
{
    public interface IPropertyService
    {
        Task<IEnumerable<PropertyDto>> GetPropertiesAsync(PropertyFilterDto filter);
        Task<PropertyDto?> GetByIdAsync(string id);
        Task CreateAsync(PropertyDto dto);
        Task UpdateAsync(PropertyDto dto);
        Task DeleteAsync(string id);
    }
}

