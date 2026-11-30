namespace MoonSharp.Interpreter.Interop.RegistrationPolicies;

internal class AutomaticRegistrationPolicy : DefaultRegistrationPolicy
{

	public AutomaticRegistrationPolicy() { }

	public virtual bool AllowTypeAutoRegistration(Type type) { }

}
