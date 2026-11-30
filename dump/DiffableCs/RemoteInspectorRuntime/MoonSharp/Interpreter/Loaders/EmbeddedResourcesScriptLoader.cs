namespace MoonSharp.Interpreter.Loaders;

internal class EmbeddedResourcesScriptLoader : ScriptLoaderBase
{
	private Assembly m_ResourceAssembly; //Field offset: 0x20
	private HashSet<String> m_ResourceNames; //Field offset: 0x28
	private string m_Namespace; //Field offset: 0x30

	public EmbeddedResourcesScriptLoader(Assembly resourceAssembly = null) { }

	private string FileNameToResource(string file) { }

	public virtual object LoadFile(string file, Table globalContext) { }

	public virtual bool ScriptFileExists(string name) { }

}
