namespace MoonSharp.Interpreter.Interop.RegistrationPolicies;

internal class PermanentRegistrationPolicy : IRegistrationPolicy
{

	public PermanentRegistrationPolicy() { }

	public override bool AllowTypeAutoRegistration(Type type) { }

	public override IUserDataDescriptor HandleRegistration(IUserDataDescriptor newDescriptor, IUserDataDescriptor oldDescriptor) { }

}
