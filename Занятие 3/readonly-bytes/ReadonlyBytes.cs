using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace hashes
{
    public class ReadonlyBytes : IEnumerable<byte>
    {
        private readonly byte[] bytes;
        private int? cachedHashCode;

        public ReadonlyBytes(params byte[] bytes)
        {
            this.bytes = bytes ?? throw new ArgumentNullException(nameof(bytes));
        }

        public int Length => bytes.Length;

        public byte this[int index] => bytes[index];

        public IEnumerator<byte> GetEnumerator()
        {
            return ((IEnumerable<byte>)bytes).GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public override bool Equals(object obj)
        {
            if (obj is ReadonlyBytes other)
            {
                if (ReferenceEquals(this, other)) return true;
                if (bytes.Length != other.bytes.Length) return false;

                return bytes.SequenceEqual(other.bytes);
            }
            return false;
        }

        public override int GetHashCode()
        {
            if (cachedHashCode.HasValue)
                return cachedHashCode.Value;

            int hash = 0;
            foreach (var b in bytes)
            {
                hash = unchecked(hash * 31 + b);
            }
            cachedHashCode = hash;
            return hash;
        }

        public override string ToString()
        {
            return "[" + string.Join(", ", bytes) + "]";
        }
    }
}
