namespace MoonSharp.Interpreter.Interop;

internal interface IGeneratorUserDataDescriptor : IUserDataDescriptor
{

	public IUserDataDescriptor Generate(Type type) { }

}
