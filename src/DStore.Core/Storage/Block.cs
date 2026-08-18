using DStore.Core.Storage;

namespace DStore.Core.Storage;

public sealed class Block
{
    public required BlockId Id { get; init; }

    public required byte[] Data { get; init; }

    public long Size => Data.LongLength;
}