namespace PGCompany;

[JsonConverter(typeof(StringEnumConverter))]
internal enum 丂丌丄丄丝丁丏丁丝 : int
{
	None = 0,
	Upgrade = 1,
	Random = 2,
	New = 3,
}
