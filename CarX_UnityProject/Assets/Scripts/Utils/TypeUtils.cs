using System;
using System.Collections.Generic;
using UnityEngine;

namespace CarXTest
{
    public static class TypeUtils
    {
        public static bool IsType<TBase, TDerived>(TBase obj, out TDerived result, bool logError = false) where TDerived : TBase
        {
            if (obj is TDerived castedObj)
            {
                result = castedObj;
                return true;
            }
            
            if (logError)
                Debug.LogError($"Invalid object to cast: {obj?.GetType().Name}. Expected '{typeof(TDerived).Name}' or subclass of it.");

            result = default;
            return false;
        }
        
        public static bool IsNotType<TBase, TDerived>(TBase obj, out TDerived result, bool logError = false) where TDerived : TBase
        {
            return !IsType(obj, out result, logError);
        }

        public static bool IsList(this Type type)
        {
            return type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>);
        }
    }
}