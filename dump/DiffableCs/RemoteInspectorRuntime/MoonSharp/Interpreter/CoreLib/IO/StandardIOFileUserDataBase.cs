namespace MoonSharp.Interpreter.CoreLib.IO;

internal class StandardIOFileUserDataBase : StreamFileUserDataBase
{

	public StandardIOFileUserDataBase() { }

	protected virtual string Close() { }

	public static StandardIOFileUserDataBase CreateInputStream(Stream stream) { }

	public static StandardIOFileUserDataBase CreateOutputStream(Stream stream) { }

}
