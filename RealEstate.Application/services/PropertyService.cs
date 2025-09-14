using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RealEstate.Application.DTOs;
using RealEstate.Application.Interfaces;
using RealEstate.Infrastructure.Models;
using RealEstate.Infrastructure.Repositories;

namespace RealEstate.Application.Services
{
    public class PropertyService : IPropertyService
    {
        private readonly IPropertyRepository _repo;

        public PropertyService(IPropertyRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<PropertyDto>> GetPropertiesAsync(PropertyFilterDto filterDto)
        {
            var repoFilter = new PropertyFilter
            {
                Name = filterDto.Name,
                Address = filterDto.Address,
                MinPrice = filterDto.MinPrice,
                MaxPrice = filterDto.MaxPrice,
                Page = filterDto.Page,
                PageSize = filterDto.PageSize
            };

            var properties = await _repo.GetAsync(repoFilter);
            return properties.Select(p => new PropertyDto
            {
                Id = p.Id,
                IdOwner = p.IdOwner,
                Name = p.Name,
                Address = p.Address,
                Price = p.Price,
                ImageUrl = p.ImageUrl
            });
        }

        public async Task<PropertyDto?> GetByIdAsync(string id)
        {
            var p = await _repo.GetByIdAsync(id);
            if (p == null) return null;
            return new PropertyDto
            {
                Id = p.Id,
                IdOwner = p.IdOwner,
                Name = p.Name,
                Address = p.Address,
                Price = p.Price,
                ImageUrl = p.ImageUrl
            };
        }

        public async Task CreateAsync(PropertyDto dto)
        {
            var model = new Property
            {
                IdOwner = dto.IdOwner,
                Name = dto.Name,
                Address = dto.Address,
                Price = dto.Price,
                ImageUrl = dto.ImageUrl
            };
            await _repo.CreateAsync(model);
        }

        public async Task UpdateAsync(PropertyDto dto)
        {
            var model = new Property
            {
                Id = dto.Id ?? string.Empty,
                IdOwner = dto.IdOwner,
                Name = dto.Name,
                Address = dto.Address,
                Price = dto.Price,
                ImageUrl = dto.ImageUrl
            };
            await _repo.UpdateAsync(model);
        }

        public async Task DeleteAsync(string id) =>
            await _repo.DeleteAsync(id);
    }
}

