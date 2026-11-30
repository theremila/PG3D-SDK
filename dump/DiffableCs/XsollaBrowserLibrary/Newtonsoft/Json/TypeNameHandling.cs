namespace Newtonsoft.Json;

[Flags]
internal enum TypeNameHandling : int
{
	None = 0,
	Objects = 1,
	Arrays = 2,
	All = 3,
	Auto = 4,
}
