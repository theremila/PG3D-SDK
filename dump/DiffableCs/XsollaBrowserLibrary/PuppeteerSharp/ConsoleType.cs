namespace PuppeteerSharp;

internal enum ConsoleType : int
{
	Log = 0,
	Debug = 1,
	Info = 2,
	Error = 3,
	Warning = 4,
	Dir = 5,
	Dirxml = 6,
	Table = 7,
	Trace = 8,
	Clear = 9,
	StartGroup = 10,
	StartGroupCollapsed = 11,
	EndGroup = 12,
	Assert = 13,
	Profile = 14,
	ProfileEnd = 15,
	Count = 16,
	TimeEnd = 17,
	Verbose = 18,
	Timestamp = 19,
}
