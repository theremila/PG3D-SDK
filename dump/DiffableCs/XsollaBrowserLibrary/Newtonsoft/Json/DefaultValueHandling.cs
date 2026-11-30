namespace Newtonsoft.Json;

[Flags]
internal enum DefaultValueHandling : int
{
	Include = 0,
	Ignore = 1,
	Populate = 2,
	IgnoreAndPopulate = 3,
}
