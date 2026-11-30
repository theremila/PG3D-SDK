namespace UnityEngine.UIElements;

[Flags]
internal enum InvokePolicy : int
{
	Default = 0,
	IncludeDisabled = 1,
	Once = 2,
}
