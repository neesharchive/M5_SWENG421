using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace COMPConsoleGUI
{
    //kk - I think we need this to be an abstract or IF to allow sublclasses to create?
    //that follows the factory method I think we are intending with this project?

    //And then the factory method should also contain the method compute that creates and used the product object (whatever module needed)
    public static class ModuleFactory
    {
        private static readonly Dictionary<string, Func<IModule>> registry =
            new(StringComparer.OrdinalIgnoreCase)
            {
                ["Initialize"] = () => new Initialize(),
                ["Sum"] = () => new Sum(),
                ["Subtract"] = () => new Subtract(),
                ["Product"] = () => new Product(),
                ["Power"] = () => new Power(),
                ["Log"] = () => new Log(),
            };

        public static bool TryCreate(string name, out IModule module)
        {
            if (registry.TryGetValue(name, out var ctor))
            {
                module = ctor();
                return true;
            }

            // Fallback reflection (future-proofing)
            var type = Assembly.GetExecutingAssembly().GetTypes()
                .FirstOrDefault(t => t.IsClass && !t.IsAbstract &&
                                     typeof(IModule).IsAssignableFrom(t) &&
                                     t.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (type != null)
            {
                module = (IModule)Activator.CreateInstance(type)!;
                return true;
            }

            module = null!;
            return false;
        }
    }
}
