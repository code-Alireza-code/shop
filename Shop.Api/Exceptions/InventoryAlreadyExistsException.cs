namespace Shop.Api.Exceptions;

public sealed class InventoryAlreadyExistsException()
  : Exception("Inventory for this product already exists.");
