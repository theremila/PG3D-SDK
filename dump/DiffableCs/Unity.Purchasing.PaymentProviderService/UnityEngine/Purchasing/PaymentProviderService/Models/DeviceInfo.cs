namespace UnityEngine.Purchasing.PaymentProviderService.Models;

[DataContract(Name = "device-info")]
[Preserve]
internal class DeviceInfo
{
	[CompilerGenerated]
	private readonly string <Language>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <Platform>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly List<String> <LocaleList>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly string <DeviceModel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly long <SystemBootTime>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly string <OsVersion>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly string <AppBundleId>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly long <TotalSpace>k__BackingField; //Field offset: 0x48

	[DataMember(Name = "appBundleId", EmitDefaultValue = False)]
	[Preserve]
	public string AppBundleId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "deviceModel", EmitDefaultValue = False)]
	[Preserve]
	public string DeviceModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "language", EmitDefaultValue = False)]
	[Preserve]
	public string Language
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "localeList", EmitDefaultValue = False)]
	[Preserve]
	public List<String> LocaleList
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "osVersion", EmitDefaultValue = False)]
	[Preserve]
	public string OsVersion
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "platform", EmitDefaultValue = False)]
	[Preserve]
	public string Platform
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "systemBootTime", EmitDefaultValue = False)]
	[Preserve]
	public long SystemBootTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "totalSpace", EmitDefaultValue = False)]
	[Preserve]
	public long TotalSpace
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Preserve]
	public DeviceInfo(string language = null, string platform = null, List<String> localeList = null, string deviceModel = null, long systemBootTime = 0, string osVersion = null, string appBundleId = null, long totalSpace = 0) { }

	[CompilerGenerated]
	public string get_AppBundleId() { }

	[CompilerGenerated]
	public string get_DeviceModel() { }

	[CompilerGenerated]
	public string get_Language() { }

	[CompilerGenerated]
	public List<String> get_LocaleList() { }

	[CompilerGenerated]
	public string get_OsVersion() { }

	[CompilerGenerated]
	public string get_Platform() { }

	[CompilerGenerated]
	public long get_SystemBootTime() { }

	[CompilerGenerated]
	public long get_TotalSpace() { }

}
