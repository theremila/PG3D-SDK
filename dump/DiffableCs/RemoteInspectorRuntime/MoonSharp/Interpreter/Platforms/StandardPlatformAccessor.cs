namespace MoonSharp.Interpreter.Platforms;

internal class StandardPlatformAccessor : PlatformAccessorBase
{

	public StandardPlatformAccessor() { }

	public virtual void DefaultPrint(string content) { }

	public virtual CoreModules FilterSupportedCoreModules(CoreModules module) { }

	public virtual string GetEnvironmentVariable(string envvarname) { }

	public virtual string GetPlatformNamePrefix() { }

	public virtual Stream IO_GetStandardStream(StandardFileType type) { }

	public virtual Stream IO_OpenFile(Script script, string filename, Encoding encoding, string mode) { }

	public virtual string IO_OS_GetTempFilename() { }

	public virtual int OS_Execute(string cmdline) { }

	public virtual void OS_ExitFast(int exitCode) { }

	public virtual void OS_FileDelete(string file) { }

	public virtual bool OS_FileExists(string file) { }

	public virtual void OS_FileMove(string src, string dst) { }

	public static FileAccess ParseFileAccess(string mode) { }

	public static FileMode ParseFileMode(string mode) { }

}
