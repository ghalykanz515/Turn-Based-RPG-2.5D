using System;
using System.Collections.Generic;
using UnityEngine;

namespace RPGTest.Architecture
{
    public class ServiceLocator
    {
        private static ServiceLocator current;
        
        public static ServiceLocator Current
        {
            get
            {
                if (current == null) Initialize();
                return current;
            }
        }

        private readonly Dictionary<Type, object> services = new Dictionary<Type, object>();

        public static void Initialize()
        {
            if (current != null) return;
            current = new ServiceLocator();
        }

        public bool Register<T>(T service)
        {
            if (Contains<T>())
            {
                return false;
            }
            services[typeof(T)] = service;
            return true;
        }

        public T Get<T>()
        {
            if (!TryGet(out T service))
            {
                Debug.LogError($"Service of type {typeof(T).Name} is not registered!");
            }
            return service;
        }

        public bool TryGet<T>(out T service)
        {
            Type type = typeof(T);
            if (services.TryGetValue(type, out object obj))
            {
                if (obj is UnityEngine.Object unityObj && unityObj == null)
                {
                    services.Remove(type);
                }
                else
                {
                    service = (T)obj;
                    return true;
                }
            }

            service = default;
            return false;
        }

        public bool Contains<T>()
        {
            return TryGet<T>(out _);
        }

        public void Unregister<T>()
        {
            services.Remove(typeof(T));
        }

        public void Unregister<T>(T instance)
        {
            Type type = typeof(T);
            if (services.TryGetValue(type, out object obj) && ReferenceEquals(obj, instance))
            {
                services.Remove(type);
            }
        }
    }
}
