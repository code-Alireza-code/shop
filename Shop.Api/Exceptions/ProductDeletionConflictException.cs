namespace Shop.Api.Exceptions;

public sealed class ProductDeletionConflictException(Exception innerException)
  : Exception(
    "The product cannot be deleted because it is referenced by related records.",
    innerException
  ) { }
