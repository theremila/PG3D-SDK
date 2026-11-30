namespace MoonSharp.Interpreter;

[Extension]
internal static class ScriptPrivateResource_Extension
{

	[Extension]
	public static void CheckScriptOwnership(IScriptPrivateResource containingResource, DynValue[] values) { }

	[Extension]
	public static void CheckScriptOwnership(IScriptPrivateResource containingResource, DynValue value) { }

	[Extension]
	public static void CheckScriptOwnership(IScriptPrivateResource resource, Script script) { }

	[Extension]
	public static void CheckScriptOwnership(IScriptPrivateResource containingResource, IScriptPrivateResource itemResource) { }

}
