using System;
using System.Collections.Generic;
using System.Text;

namespace DStore.Core.Storage
{
    public readonly record struct BlockId(string Value)
    {
        public override string ToString() => Value;
    }
}
