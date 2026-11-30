namespace MoonSharp.Interpreter.Interop.BasicDescriptors;

[Flags]
internal enum MemberDescriptorAccess : int
{
	CanRead = 1,
	CanWrite = 2,
	CanExecute = 4,
}
