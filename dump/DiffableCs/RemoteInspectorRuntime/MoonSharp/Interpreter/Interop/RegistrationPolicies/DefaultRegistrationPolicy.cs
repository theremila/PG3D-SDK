namespace MoonSharp.Interpreter.Interop.RegistrationPolicies;

internal class DefaultRegistrationPolicy : IRegistrationPolicy
{

	public DefaultRegistrationPolicy() { }

	public override bool AllowTypeAutoRegistration(Type type) { }

	public override IUserDataDescriptor HandleRegistration(IUserDataDescriptor newDescriptor, IUserDataDescriptor oldDescriptor) { }

}
