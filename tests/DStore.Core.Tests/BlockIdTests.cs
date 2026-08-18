using DStore.Core.Storage;
using System;
using System.Collections.Generic;
using System.Text;

namespace DStore.Core.Tests
{
    public class BlockIdTests
    {
        [Fact]
        public void BlockId_ShouldStoreValue()
        {
            string value = "abc123";
            BlockId blockId = new BlockId(value);

            Action.Equals(value, blockId.Value);
            Action.Equals(value, blockId.ToString());
        }
    }
}
