using System;
using System.Collections.Generic;
using System.Text;
using System.Security.Cryptography;

namespace DStore.Core.Storage
{
    public static class BlockIdentifier
    {
        public static BlockId Calculate(ReadOnlySpan<byte> data)
        {
            var hash = SHA256.HashData(data);
            return new BlockId(Convert.ToHexString(hash).ToLowerInvariant());
        }
    }
}
