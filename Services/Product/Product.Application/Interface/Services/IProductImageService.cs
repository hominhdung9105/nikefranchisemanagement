using Product.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Application.Interface.Services
{
    public interface IProductImageService
    {
        Task AddImageAsync(Guid productId, ProductImage image);
        Task RemoveImageAsync(Guid imageId);
        Task SetPrimaryImageAsync(Guid imageId); // Practical addition
    }
}
