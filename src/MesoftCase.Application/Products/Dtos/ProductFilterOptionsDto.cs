namespace MesoftCase.Application.Products.Dtos;

public sealed record ProductFilterOptionsDto(
    IReadOnlyList<string> Categories,
    IReadOnlyList<string> Colors,
    IReadOnlyList<int> MemoryOptionsGb,
    IReadOnlyList<int> StorageOptionsGb)
{
    public static ProductFilterOptionsDto Empty { get; } = new([], [], [], []);
}
