namespace MesoftCase.Application.Products.Dtos;

public sealed record ProductSummaryDto(
    Guid Id,
    string Name,
    string Slug,
    string ShortDescription,
    string Category,
    decimal StartingPrice,
    int AvailableColorCount,
    bool IsInStock,
    Guid? PreferredVariantId,
    string ImagePath);
