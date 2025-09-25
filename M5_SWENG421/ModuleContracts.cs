namespace COMPConsoleGUI
{
     //kk-if this is the product class I think we just need an IModule IF then the subclasses are concrete and they implement compute accordingly (sum, sub, exp, etc..)
    // Root interface for all modules
    public interface IModule
    {
        string Name { get; }
    }

    // For modules that require an input (Initialize, Sum, Subtract, Product, Power)
    public interface IInputModule : IModule
    {
        void Compute(double input);
    }

    // For modules that do not require input (Log, future no-input modules)
    public interface INoInputModule : IModule
    {
        void Compute();
    }

    // Abstract base: provides the Name property so modules don’t duplicate it
    public abstract class ModuleBase : IModule
    {
        public string Name { get; protected set; }

        protected ModuleBase(string name)
        {
            Name = name;
        }
    }
}
