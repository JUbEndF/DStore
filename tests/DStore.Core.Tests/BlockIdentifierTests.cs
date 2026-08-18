using DStore.Core.Storage;
using System;
using System.Collections.Generic;
using System.Text;

namespace DStore.Core.Tests
{
    public class BlockIdentifierTests
    {
        [Fact]
        public void SameDataProducesSameId()
        {
            var data = Encoding.UTF8.GetBytes("Hello DStore");

            var id1 = BlockIdentifier.Calculate(data);
            var id2 = BlockIdentifier.Calculate(data);

            Assert.Equal(id1, id2);
        }

        [Fact]
        public void DifferentDataProducesDifferentId()
        {
            var data1 = Encoding.UTF8.GetBytes("Hello");
            var data2 = Encoding.UTF8.GetBytes("Hello!");

            var id1 = BlockIdentifier.Calculate(data1);
            var id2 = BlockIdentifier.Calculate(data2);

            Assert.NotEqual(id1, id2);
        }

        [Fact]
        public void IdContainsSha256Hash()
        {
            var data = Encoding.UTF8.GetBytes("Hello");

            var id = BlockIdentifier.Calculate(data);

            Assert.Equal(64, id.Value.Length);
        }
    }
}
