using DStore.Core.Storage;
using System;
using System.Collections.Generic;
using System.Text;

namespace DStore.Storage
{
    internal class FileSystemBlockStore : IBlockStore
    {

        public Task DeleteAsync(BlockId id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ExistsAsync(BlockId id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task<Block?> GetAsync(BlockId id, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public Task PutAsync(Block block, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }
    }
}
