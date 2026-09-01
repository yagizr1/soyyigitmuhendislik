using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace GioWeb.Services
{
    public static class SearchHelper
    {
        public static IEnumerable<T> GlobalFilter<T>(this IEnumerable<T> source, string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return source;

            return source.Where(item => MatchesSearch(item, query, 0));
        }

        private static bool MatchesSearch(object? item, string query, int depth)
        {
            if (item == null || depth > 2) return false; // Prevent infinite loops and too deep nested searches
            
            var type = item.GetType();
            
            // If it's a primitive or string type
            if (type == typeof(string) || type.IsPrimitive || type == typeof(decimal) || type == typeof(DateTime))
            {
                var val = item.ToString();
                return !string.IsNullOrEmpty(val) && val.Contains(query, StringComparison.OrdinalIgnoreCase);
            }

            var properties = type.GetProperties();
            foreach (var p in properties)
            {
                var pType = p.PropertyType;

                try
                {
                    // Basic flat search
                    if (pType == typeof(string) || pType.IsPrimitive || pType == typeof(decimal) || pType == typeof(DateTime) || Nullable.GetUnderlyingType(pType) != null)
                    {
                        var val = p.GetValue(item)?.ToString();
                        if (!string.IsNullOrEmpty(val) && val.Contains(query, StringComparison.OrdinalIgnoreCase))
                        {
                            return true;
                        }
                    }
                    // Recursive nested search for Navigation Properties (e.g. Product.Category.NameTr)
                    else if (pType.IsClass && pType != typeof(string) && !typeof(IEnumerable).IsAssignableFrom(pType))
                    {
                        var nestedItem = p.GetValue(item);
                        if (nestedItem != null)
                        {
                            if (MatchesSearch(nestedItem, query, depth + 1))
                            {
                                return true;
                            }
                        }
                    }
                }
                catch { } // Ignore accessor issues
            }
            return false;
        }
    }
}
