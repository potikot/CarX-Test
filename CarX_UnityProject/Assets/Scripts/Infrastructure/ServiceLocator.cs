using System;
using System.Collections;
using System.Collections.Generic;

namespace CarXTest
{
    public static class ServiceLocator
    {
        private static readonly Dictionary<Type, object> m_services = new();

        public static bool Register(object service)
        {
            return Register(service.GetType(), service);
        }
        
        public static bool RegisterAsList(object service)
        {
            return RegisterAsList(service.GetType(), service);
        }
        
        public static bool Register(Type type, object service)
        {
            return type.IsAssignableFrom(service.GetType())
                   && m_services.TryAdd(type, service);
        }
        
        public static bool RegisterAsList(Type type, object service)
        {
            if (!type.IsList())
                return false;

            if (type.IsAssignableFrom(service.GetType()))
                return m_services.TryAdd(type, service);
            
            var args = type.GetGenericArguments();
            if (args.Length != 1)
                return false;
            
            Type itemType = args[0];
            if (!itemType.IsAssignableFrom(service.GetType()))
                return false;
            
            if (m_services.TryGetValue(type, out object value))
            {
                (value as IList)!.Add(service);
                return true;
            }

            IList list = (IList)Activator.CreateInstance(type);
            list.Add(service);

            return m_services.TryAdd(type, list);
        }
        
        public static bool Remove<T>()
        {
            return Remove(typeof(T));
        }
        
        public static bool Remove(Type type)
        {
            return m_services.Remove(type);
        }
        
        public static T Get<T>()
        {
            return (T)Get(typeof(T));
        }
        
        public static object Get(Type type)
        {
            TryGet(type, out object service);
            return service;
        }

        public static bool TryGet<T>(out T service)
        {
            if (TryGet(typeof(T), out object obj))
            {
                service = (T)obj;
                return true;
            }

            service = default;
            return false;
        }

        public static bool TryGet(Type type, out object service)
        {
            return m_services.TryGetValue(type, out service);
        }
    }
}