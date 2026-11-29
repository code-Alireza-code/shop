namespace Shop.Api.Exceptions;

public sealed class CategoryDeletionConflictException(Exception innerException)
  : Exception(
    "The category cannot be deleted because it is referenced by related records.",
    innerException
  ) { }
