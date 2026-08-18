using System;
using System.Collections.Generic;
using System.Text;

namespace DStore.Core.Storage
{
    public interface IBlockStore
    {
        Task PutAsync(
            Block block,
            CancellationToken cancellationToken = default);

        Task<Block?> GetAsync(
            BlockId id,
            CancellationToken cancellationToken = default);

        Task<bool> ExistsAsync(
            BlockId id,
            CancellationToken cancellationToken = default);

        Task DeleteAsync(
            BlockId id,
            CancellationToken cancellationToken = default);
    }
}
