namespace MoonSharp.Interpreter;

[Flags]
internal enum TypeValidationFlags : int
{
	None = 0,
	AllowNil = 1,
	AutoConvert = 2,
	Default = 2,
}
