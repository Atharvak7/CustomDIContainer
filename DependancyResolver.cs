using CustomDIContainer.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomDIContainer
{
    public class DependancyResolver
    {
        DependancyContainer _container;
        private List<object> singletonServices;
        public DependancyResolver(DependancyContainer container)
        {
            _container = container;
            singletonServices = new List<object>();
        }

        public T GetService<T>()
        {
            var dependancy = _container.GetDependancy(typeof(T));
            if(dependancy.Value == "Transient")
                return (T)ResolveDependancy(typeof(T));
            else
            {
                var dependancyInstance = singletonServices.FirstOrDefault(x => x.GetType() == typeof(T));
                if(dependancyInstance != null)
                    return (T)dependancyInstance;
                var instance = (T)ResolveDependancy(typeof(T));
                singletonServices.Add(instance);
                return instance;
            }
        }

        private object ResolveDependancy(Type type)
        {
            var dependancyData = _container.GetDependancy(type);
            var dependancy = dependancyData.Key;
            var constructor = dependancy.GetConstructors().First();
            var parameters = constructor.GetParameters();
            if (parameters != null && parameters.Length > 0)
            {
                var parameterInstances = new List<object>();
                foreach (var parameter in parameters)
                {
                    var parameterInstance = ResolveDependancy(parameter.ParameterType);
                    parameterInstances.Add(parameterInstance);
                }
                return Activator.CreateInstance(dependancy, parameterInstances.ToArray());
            }
            return Activator.CreateInstance(dependancy);
        }
    }
}
