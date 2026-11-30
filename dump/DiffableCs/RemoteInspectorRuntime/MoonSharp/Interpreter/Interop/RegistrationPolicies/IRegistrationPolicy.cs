namespace MoonSharp.Interpreter.Interop.RegistrationPolicies;

internal interface IRegistrationPolicy
{

	public bool AllowTypeAutoRegistration(Type type) { }

	public IUserDataDescriptor HandleRegistration(IUserDataDescriptor newDescriptor, IUserDataDescriptor oldDescriptor) { }

}
