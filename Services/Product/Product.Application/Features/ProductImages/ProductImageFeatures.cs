using MediatR;
using Product.Application.Interface.Repositories;
using Product.Domain.Entities;
using Shared.Common;
using Shared.Common.Exceptions;

namespace Product.Application.Features.ProductImages;

public record AddProductImageCommand(Guid ProductId, ProductImage Image) : IRequest<ApiResponse<ProductImage>>;
public record RemoveProductImageCommand(Guid ImageId) : IRequest<Unit>;
public record SetPrimaryProductImageCommand(Guid ImageId) : IRequest<Unit>;

public class AddProductImageCommandHandler : IRequestHandler<AddProductImageCommand, ApiResponse<ProductImage>>
{
    private readonly IUnitOfWork _unitOfWork;

    public AddProductImageCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<ApiResponse<ProductImage>> Handle(AddProductImageCommand request, CancellationToken cancellationToken)
    {
        request.Image.ProductId = request.ProductId;
        var existingImages = await _unitOfWork.ProductImages.GetByProductIdAsync(request.ProductId);
        if (!existingImages.Any())
            request.Image.IsMain = true;

        if (request.Image.IsMain)
        {
            foreach (var existingImage in existingImages)
            {
                if (existingImage.IsMain)
                {
                    existingImage.IsMain = false;
                    await _unitOfWork.ProductImages.UpdateAsync(existingImage);
                }
            }
        }

        await _unitOfWork.ProductImages.AddAsync(request.Image);
        await _unitOfWork.SaveChangesAsync();
        return ApiResponse<ProductImage>.Success(request.Image);
    }
}

public class RemoveProductImageCommandHandler : IRequestHandler<RemoveProductImageCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;

    public RemoveProductImageCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Unit> Handle(RemoveProductImageCommand request, CancellationToken cancellationToken)
    {
        var image = await _unitOfWork.ProductImages.GetByIdAsync(request.ImageId);
        if (image == null)
            throw new ApiException(ResponseError.ProductImageNotFound);

        await _unitOfWork.ProductImages.DeleteAsync(image);
        await _unitOfWork.SaveChangesAsync();
        return Unit.Value;
    }
}

public class SetPrimaryProductImageCommandHandler : IRequestHandler<SetPrimaryProductImageCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;

    public SetPrimaryProductImageCommandHandler(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    public async Task<Unit> Handle(SetPrimaryProductImageCommand request, CancellationToken cancellationToken)
    {
        var image = await _unitOfWork.ProductImages.GetByIdAsync(request.ImageId);
        if (image == null)
            throw new ApiException(ResponseError.ProductImageNotFound);

        var allImages = await _unitOfWork.ProductImages.GetByProductIdAsync(image.ProductId);
        foreach (var img in allImages)
        {
            img.IsMain = img.Id == request.ImageId;
            await _unitOfWork.ProductImages.UpdateAsync(img);
        }

        await _unitOfWork.SaveChangesAsync();
        return Unit.Value;
    }
}
