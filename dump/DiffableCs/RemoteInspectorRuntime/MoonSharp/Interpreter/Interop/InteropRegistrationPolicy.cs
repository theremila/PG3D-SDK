namespace MoonSharp.Interpreter.Interop;

internal static class InteropRegistrationPolicy
{

	public static IRegistrationPolicy Automatic
	{
		 get { } //Length: 68
	}

	public static IRegistrationPolicy Default
	{
		 get { } //Length: 68
	}

	[Obsolete("Please use InteropRegistrationPolicy.Default instead.")]
	public static IRegistrationPolicy Explicit
	{
		 get { } //Length: 68
	}

	public static IRegistrationPolicy get_Automatic() { }

	public static IRegistrationPolicy get_Default() { }

	public static IRegistrationPolicy get_Explicit() { }

}
