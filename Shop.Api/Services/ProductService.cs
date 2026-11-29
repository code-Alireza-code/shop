namespace Shop.Api.Services;

using Microsoft.Data.SqlClient;
using Shop.Api.DTOs.Products;
using Shop.Api.Entities;
using Shop.Api.Exceptions;
using Shop.Api.Repositories.Interfaces;
using Shop.Api.Services.Interfaces;

public class ProductService(
  IProductRepository productRepository,
  ICategoryRepository categoryRepository
) : IProductService
{
  private ProductResponse ProductResponseMap(Product product)
  {
    return new ProductResponse(
      product.Id,
      product.Name,
      product.Description,
      product.Price,
      product.CategoryId,
      product.SKU,
      product.IsActive,
      product.CreatedAt,
      product.UpdatedAt
    );
  }

  public async Task<ServiceResult<ProductResponse>> CreateAsync(
    CreateProductRequest request,
    CancellationToken cancellationToken
  )
  {
    var categoryExists = await categoryRepository.ExistsAsync(
      request.CategoryId,
      cancellationToken
    );

    if (!categoryExists)
    {
      return ServiceResult<ProductResponse>.Failure(
        "The specified category does not exist.",
        ServiceErrorCode.CategoryNotFound
      );
    }

    var skuExists = await productRepository.ExistsBySkuAsync(request.SKU, cancellationToken);

    if (skuExists)
    {
      return ServiceResult<ProductResponse>.Failure(
        "A product with this SKU already exists.",
        ServiceErrorCode.DuplicateSku
      );
    }

    try
    {
      var newProduct = await productRepository.CreateAsync(
        request.Name,
        request.Description,
        request.Price,
        request.CategoryId,
        request.SKU,
        cancellationToken
      );

      return ServiceResult<ProductResponse>.Success(ProductResponseMap(newProduct));
    }
    catch (DuplicateSkuException ex)
    {
      return ServiceResult<ProductResponse>.Failure(ex.Message, ServiceErrorCode.DuplicateSku);
    }
  }

  public async Task<IReadOnlyList<ProductResponse>> GetAllAsync(CancellationToken cancellationToken)
  {
    var products = await productRepository.GetAllAsync(cancellationToken);

    return [.. products.Select(ProductResponseMap)];
  }

  public async Task<ProductResponse?> GetByIdAsync(int id, CancellationToken cancellationToken)
  {
    var product = await productRepository.GetByIdAsync(id, cancellationToken);

    if (product is null)
    {
      return null;
    }

    return ProductResponseMap(product);
  }

  public async Task<ServiceResult<ProductResponse>> UpdateAsync(
    int id,
    string name,
    string? description,
    decimal price,
    int categoryId,
    string sku,
    CancellationToken cancellationToken
  )
  {
    var productExists = await productRepository.ExistsByIdAsync(id, cancellationToken);

    if (!productExists)
    {
      return ServiceResult<ProductResponse>.Failure(
        "The specified product does not exist.",
        ServiceErrorCode.ProductNotFound
      );
    }

    var categoryExists = await categoryRepository.ExistsAsync(categoryId, cancellationToken);

    if (!categoryExists)
    {
      return ServiceResult<ProductResponse>.Failure(
        "The specified category does not exist.",
        ServiceErrorCode.CategoryNotFound
      );
    }

    var skuExists = await productRepository.ExistsBySkuAsync(sku, id, cancellationToken);

    if (skuExists)
    {
      return ServiceResult<ProductResponse>.Failure(
        "A product with this SKU already exists.",
        ServiceErrorCode.DuplicateSku
      );
    }

    try
    {
      var updatedProduct = await productRepository.UpdateAsync(
        id,
        name,
        description,
        price,
        categoryId,
        sku,
        cancellationToken
      );

      if (updatedProduct is null)
      {
        return ServiceResult<ProductResponse>.Failure(
          "The specified product does not exist.",
          ServiceErrorCode.ProductNotFound
        );
      }

      return ServiceResult<ProductResponse>.Success(ProductResponseMap(updatedProduct));
    }
    catch (DuplicateSkuException ex)
    {
      return ServiceResult<ProductResponse>.Failure(ex.Message, ServiceErrorCode.DuplicateSku);
    }
  }

  public async Task<ServiceResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken)
  {
    try
    {
      var successDelete = await productRepository.DeleteAsync(id, cancellationToken);

      if (!successDelete)
      {
        return ServiceResult<bool>.Failure("product not found.", ServiceErrorCode.ProductNotFound);
      }
    }
    catch (ProductDeletionConflictException ex)
    {
      return ServiceResult<bool>.Failure(ex.Message, ServiceErrorCode.ProductDeletionConflict);
    }

    return ServiceResult<bool>.Success(true);
  }
}
