namespace Shop.Api.Exceptions;

public sealed class DuplicateSkuException()
  : Exception("A product with this SKU already exists.")
{ }
