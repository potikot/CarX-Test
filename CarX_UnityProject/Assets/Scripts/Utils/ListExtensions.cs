using System.Collections.Generic;

namespace CarXTest
{
    public static class ListExtensions
    {
        public static bool InRange<T>(this IReadOnlyList<T> list, int index)
        {
            if (list == null)
                return false;
            
            return index >= 0 && index < list.Count;
        }
        
        public static T Random<T>(this IReadOnlyList<T> list)
        {
            if (list == null || list.Count == 0)
                return default;
            
            return list[UnityEngine.Random.Range(0, list.Count)];
        }
    }
}