namespace Shop.Api.Exceptions;

public sealed class InventoryProductNotFoundException()
  : Exception("The specified product does not exist.");
