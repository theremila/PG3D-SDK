namespace MoonSharp.Interpreter.Platforms;

internal abstract class PlatformAccessorBase : IPlatformAccessor
{

	protected PlatformAccessorBase() { }

	[Obsolete("Replace with DefaultInput(string)")]
	public override string DefaultInput() { }

	public override string DefaultInput(string prompt) { }

	public abstract void DefaultPrint(string content) { }

	public abstract CoreModules FilterSupportedCoreModules(CoreModules module) { }

	public abstract string GetEnvironmentVariable(string envvarname) { }

	public override string GetPlatformName() { }

	public abstract string GetPlatformNamePrefix() { }

	private string GetUnityPlatformName() { }

	private string GetUnityRuntimeName() { }

	public abstract Stream IO_GetStandardStream(StandardFileType type) { }

	public abstract Stream IO_OpenFile(Script script, string filename, Encoding encoding, string mode) { }

	public abstract string IO_OS_GetTempFilename() { }

	public override bool IsRunningOnAOT() { }

	public abstract int OS_Execute(string cmdline) { }

	public abstract void OS_ExitFast(int exitCode) { }

	public abstract void OS_FileDelete(string file) { }

	public abstract bool OS_FileExists(string file) { }

	public abstract void OS_FileMove(string src, string dst) { }

}
