using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace DStore.Storage
{
    public sealed class FileChunker
    {
        private readonly int _blockSize;

        public FileChunker(int blockSize)
        {
            _blockSize = blockSize;
        }

        public async IAsyncEnumerable<byte[]> ReadAsync(
            Stream source, 
            [EnumeratorCancellation]CancellationToken cancellationToken
            )
        {
            var buffer = new byte[_blockSize];
            int bytesRead = 0;
            while((bytesRead = await source.ReadAsync( 
                buffer.AsMemory(0,buffer.Length),
                cancellationToken)) > 0)
            {
                yield return buffer[..bytesRead].ToArray();
            }

        }
    }
}
