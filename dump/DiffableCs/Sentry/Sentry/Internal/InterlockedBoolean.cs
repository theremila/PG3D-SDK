namespace Sentry.Internal;

internal struct InterlockedBoolean
{
	private int _value; //Field offset: 0x0

	public InterlockedBoolean(bool value) { }

	public bool CompareExchange(bool value, bool comparand) { }

	public bool Exchange(bool newValue) { }

	public static bool op_Implicit(InterlockedBoolean this) { }

	public static InterlockedBoolean op_Implicit(bool this) { }

}
