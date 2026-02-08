using Product.Application.Interface.Repositories;
using Product.Application.Interface.Services;
using Product.Domain.Entities;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Product.Application.Services
{
    public class ProductImageService : IProductImageService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProductImageService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task AddImageAsync(Guid productId, ProductImage image)
        {
            image.ProductId = productId;
            // If it's the first image, make it primary by default if not specified
            var existingImages = await _unitOfWork.ProductImages.GetByProductIdAsync(productId);
            if (!existingImages.Any())
            {
                image.IsMain = true;
            }

            if (image.IsMain)
            {
                // Unset other main images
                foreach (var existingImage in existingImages)
                {
                    if (existingImage.IsMain)
                    {
                        existingImage.IsMain = false;
                        await _unitOfWork.ProductImages.UpdateAsync(existingImage);
                    }
                }
            }

            await _unitOfWork.ProductImages.AddAsync(image);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task RemoveImageAsync(Guid imageId)
        {
            var image = await _unitOfWork.ProductImages.GetByIdAsync(imageId);
            if (image != null)
            {
                await _unitOfWork.ProductImages.DeleteAsync(image);
                await _unitOfWork.SaveChangesAsync();
            }
        }

        public async Task SetPrimaryImageAsync(Guid imageId)
        {
            var image = await _unitOfWork.ProductImages.GetByIdAsync(imageId);
            if (image == null) return;

            var allImages = await _unitOfWork.ProductImages.GetByProductIdAsync(image.ProductId);
            
            foreach (var img in allImages)
            {
                if (img.Id == imageId)
                {
                    img.IsMain = true;
                }
                else if (img.IsMain)
                {
                    img.IsMain = false;
                }
                await _unitOfWork.ProductImages.UpdateAsync(img);
            }
            
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
