namespace Shop.Api.Services;

public enum ServiceErrorCode
{
  None,
  CategoryNotFound,
  DuplicateSku,
  ProductNotFound,
  InventoryAlreadyExists,
  ProductDeletionConflict,
  CategoryDeletionConflict,
  InventoryNotFound,
};
