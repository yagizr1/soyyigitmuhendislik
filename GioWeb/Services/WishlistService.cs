using System;
using System.Collections.Generic;

namespace GioWeb.Services
{
    public class WishlistService
    {
        private readonly List<int> _wishlist = new();
        public event Action? OnChange;

        public IReadOnlyList<int> Items => _wishlist.AsReadOnly();

        public void Toggle(int productId)
        {
            if (_wishlist.Contains(productId))
                _wishlist.Remove(productId);
            else
                _wishlist.Add(productId);
            
            NotifyStateChanged();
        }

        public bool IsLiked(int productId) => _wishlist.Contains(productId);

        public void Clear()
        {
            _wishlist.Clear();
            NotifyStateChanged();
        }

        private void NotifyStateChanged() => OnChange?.Invoke();
    }
}
