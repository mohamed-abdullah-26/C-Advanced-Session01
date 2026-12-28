using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_Session01.Complete_Exercise
{
    internal class Cache<TKey, TValue> where TKey : notnull
    {
        private readonly Dictionary<TKey, (TValue Value, DateTime? ExpiresAtUtc)> _items = new();
        public void Add(TKey key, TValue value, TimeSpan? expiration = null) =>
        _items[key] = (value, expiration.HasValue ? DateTime.UtcNow + expiration.Value : null);


        private bool TryGetValid(TKey key, out (TValue Value, DateTime? ExpiresAtUtc) item)
        {
            if (_items.TryGetValue(key, out item))
            {
                if (!item.ExpiresAtUtc.HasValue || DateTime.UtcNow < item.ExpiresAtUtc.Value)
                    return true;

                _items.Remove(key);
            }

            item = default;
            return false;
        }


        public TValue? Get(TKey key) =>
        TryGetValid(key, out var item) ? item.Value : default;

        public bool Remove(TKey key) => _items.Remove(key);

        public bool Contains(TKey key) => TryGetValid(key, out _);
    }
}
}
