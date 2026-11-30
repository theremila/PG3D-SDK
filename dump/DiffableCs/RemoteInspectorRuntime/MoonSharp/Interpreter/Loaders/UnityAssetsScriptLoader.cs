namespace MoonSharp.Interpreter.Loaders;

internal class UnityAssetsScriptLoader : ScriptLoaderBase
{
	public const string DEFAULT_PATH; //Field offset: 0x0
	private Dictionary<String, String> m_Resources; //Field offset: 0x20

	public UnityAssetsScriptLoader(string assetsPath = null) { }

	public UnityAssetsScriptLoader(Dictionary<String, String> scriptToCodeMap) { }

	private string GetFileName(string filename) { }

	public String[] GetLoadedScripts() { }

	public virtual object LoadFile(string file, Table globalContext) { }

	private void LoadResourcesWithReflection(string assetsPath) { }

	public virtual bool ScriptFileExists(string file) { }

}
