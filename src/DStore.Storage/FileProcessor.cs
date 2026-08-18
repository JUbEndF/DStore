using System;
using System.Collections.Generic;
using System.Text;
using DStore.Core.Storage;
namespace DStore.Storage
{
    public sealed class FileProcessor
    {
        private readonly FileChunker _chunker;
        private readonly IBlockStore _blockStore;

        public FileProcessor(FileChunker chunker, IBlockStore blockStore)
        {
            _chunker = chunker;
            _blockStore = blockStore;
        }

        public async Task ProcessAsync(
        Stream source,
        CancellationToken cancellationToken = default)
        {
            await foreach (var chunk in _chunker.ReadAsync(
                    source,
                    cancellationToken)
                )
            {
                var data = chunk.ToArray();

                var blockId = BlockIdentifier.Calculate(data);

                var block = new Block
                {
                    Id = blockId,
                    Data = data
                };

                await _blockStore.PutAsync(
                    block,
                    cancellationToken);
            }
        }
    }
}
