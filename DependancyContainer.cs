using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomDIContainer
{
    public class DependancyContainer
    {
        Dictionary<Type, string> _dependacies;

        public DependancyContainer()
        {
            _dependacies = new Dictionary<Type, string>();
        }

        public void AddSingleton(Type type)
        {
            _dependacies ??= new Dictionary<Type, string>();
            _dependacies.Add(type, "Singleton");
        }

        public void AddTransient(Type type)
        {
            _dependacies ??= new Dictionary<Type, string>();
            _dependacies.Add(type, "Transient");
        }

        public KeyValuePair<Type, string> GetDependancy(Type type)
        {
            return _dependacies.First(t => t.Key.Name == type.Name);
        }
    }
}
