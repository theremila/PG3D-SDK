namespace Newtonsoft.Json;

[Flags]
internal enum PreserveReferencesHandling : int
{
	None = 0,
	Objects = 1,
	Arrays = 2,
	All = 3,
}
