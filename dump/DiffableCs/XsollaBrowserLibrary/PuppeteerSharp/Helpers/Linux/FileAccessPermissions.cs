namespace PuppeteerSharp.Helpers.Linux;

[Flags]
internal enum FileAccessPermissions : uint
{
	OtherExecute = 1,
	OtherWrite = 2,
	OtherRead = 4,
	GroupExecute = 8,
	GroupWrite = 16,
	GroupRead = 32,
	UserExecute = 64,
	UserWrite = 128,
	UserRead = 256,
	OtherReadWriteExecute = 7,
	GroupReadWriteExecute = 56,
	UserReadWriteExecute = 448,
	DefaultPermissions = 438,
	AllPermissions = 511,
}
