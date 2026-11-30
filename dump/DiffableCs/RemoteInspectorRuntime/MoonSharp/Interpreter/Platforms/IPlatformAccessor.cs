namespace MoonSharp.Interpreter.Platforms;

internal interface IPlatformAccessor
{

	public string DefaultInput(string prompt) { }

	public void DefaultPrint(string content) { }

	public CoreModules FilterSupportedCoreModules(CoreModules module) { }

	public string GetEnvironmentVariable(string envvarname) { }

	public string GetPlatformName() { }

	public Stream IO_GetStandardStream(StandardFileType type) { }

	public Stream IO_OpenFile(Script script, string filename, Encoding encoding, string mode) { }

	public string IO_OS_GetTempFilename() { }

	public bool IsRunningOnAOT() { }

	public int OS_Execute(string cmdline) { }

	public void OS_ExitFast(int exitCode) { }

	public void OS_FileDelete(string file) { }

	public bool OS_FileExists(string file) { }

	public void OS_FileMove(string src, string dst) { }

}
