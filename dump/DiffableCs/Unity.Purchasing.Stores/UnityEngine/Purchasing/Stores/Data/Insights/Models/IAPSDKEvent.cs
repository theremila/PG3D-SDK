namespace UnityEngine.Purchasing.Stores.Data.Insights.Models;

[Nullable(0)]
[NullableContext(2)]
internal sealed class IAPSDKEvent
{
	[CompilerGenerated]
	private DateTime <Timestamp>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[Nullable(1)]
	private string <EventUuid>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private string <SessionId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <FirebaseSessionId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[Nullable(1)]
	private string <ProjectId>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[Nullable(1)]
	private string <EnvironmentId>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[Nullable(1)]
	private string <IapSdkVersion>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[Nullable(1)]
	private string <EngineVersion>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private ConsentState <UnityConsentStateAdsIntent>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private ConsentState <UnityConsentStateAnalyticsIntent>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private PlayerIdentity <UnityIdentities>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private DeviceInfo <DeviceInfo>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private Reporting <Reporting>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private Nullable<DateTime> <InstallationTimestamp>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private Store <Store>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private OrderData <Order>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private IEventVariant <EventData>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[Nullable(1)]
	private string <ApplicationVersion>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private string <ImpressionId>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private string <FirebaseAppId>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	private string <InstallMode>k__BackingField; //Field offset: 0xB0

	[Nullable(1)]
	public string ApplicationVersion
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 8
		[CompilerGenerated]
		[NullableContext(1)]
		 set { } //Length: 19
	}

	public DeviceInfo DeviceInfo
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[Nullable(1)]
	public string EngineVersion
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 5
		[CompilerGenerated]
		[NullableContext(1)]
		 set { } //Length: 13
	}

	[Nullable(1)]
	public string EnvironmentId
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 5
		[CompilerGenerated]
		[NullableContext(1)]
		 set { } //Length: 13
	}

	public IEventVariant EventData
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	[Nullable(1)]
	public string EventUuid
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 5
		[CompilerGenerated]
		[NullableContext(1)]
		 set { } //Length: 13
	}

	public string FirebaseAppId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public string FirebaseSessionId
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[Nullable(1)]
	public string IapSdkVersion
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 5
		[CompilerGenerated]
		[NullableContext(1)]
		 set { } //Length: 13
	}

	public string ImpressionId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public Nullable<DateTime> InstallationTimestamp
	{
		[CompilerGenerated]
		 get { } //Length: 11
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public string InstallMode
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	public OrderData Order
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		 set { } //Length: 19
	}

	[Nullable(1)]
	public string ProjectId
	{
		[CompilerGenerated]
		[NullableContext(1)]
		 get { } //Length: 5
		[CompilerGenerated]
		[NullableContext(1)]
		 set { } //Length: 13
	}

	public Reporting Reporting
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string SessionId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Store Store
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		 set { } //Length: 7
	}

	public DateTime Timestamp
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public ConsentState UnityConsentStateAdsIntent
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ConsentState UnityConsentStateAnalyticsIntent
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public PlayerIdentity UnityIdentities
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IAPSDKEvent() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public string get_ApplicationVersion() { }

	[CompilerGenerated]
	public DeviceInfo get_DeviceInfo() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public string get_EngineVersion() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public string get_EnvironmentId() { }

	[CompilerGenerated]
	public IEventVariant get_EventData() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public string get_EventUuid() { }

	[CompilerGenerated]
	public string get_FirebaseAppId() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public string get_IapSdkVersion() { }

	[CompilerGenerated]
	public string get_ImpressionId() { }

	[CompilerGenerated]
	public Nullable<DateTime> get_InstallationTimestamp() { }

	[CompilerGenerated]
	public string get_InstallMode() { }

	[CompilerGenerated]
	public OrderData get_Order() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public string get_ProjectId() { }

	[CompilerGenerated]
	public Reporting get_Reporting() { }

	[CompilerGenerated]
	public string get_SessionId() { }

	[CompilerGenerated]
	public Store get_Store() { }

	[CompilerGenerated]
	public DateTime get_Timestamp() { }

	[CompilerGenerated]
	public ConsentState get_UnityConsentStateAdsIntent() { }

	[CompilerGenerated]
	public ConsentState get_UnityConsentStateAnalyticsIntent() { }

	[CompilerGenerated]
	public PlayerIdentity get_UnityIdentities() { }

	[CompilerGenerated]
	[NullableContext(1)]
	public void set_ApplicationVersion(string value) { }

	[CompilerGenerated]
	public void set_DeviceInfo(DeviceInfo value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public void set_EngineVersion(string value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public void set_EnvironmentId(string value) { }

	[CompilerGenerated]
	public void set_EventData(IEventVariant value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public void set_EventUuid(string value) { }

	[CompilerGenerated]
	public void set_FirebaseAppId(string value) { }

	[CompilerGenerated]
	public void set_FirebaseSessionId(string value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public void set_IapSdkVersion(string value) { }

	[CompilerGenerated]
	public void set_ImpressionId(string value) { }

	[CompilerGenerated]
	public void set_InstallationTimestamp(Nullable<DateTime> value) { }

	[CompilerGenerated]
	public void set_InstallMode(string value) { }

	[CompilerGenerated]
	public void set_Order(OrderData value) { }

	[CompilerGenerated]
	[NullableContext(1)]
	public void set_ProjectId(string value) { }

	[CompilerGenerated]
	public void set_Reporting(Reporting value) { }

	[CompilerGenerated]
	public void set_SessionId(string value) { }

	[CompilerGenerated]
	public void set_Store(Store value) { }

	[CompilerGenerated]
	public void set_Timestamp(DateTime value) { }

	[CompilerGenerated]
	public void set_UnityConsentStateAdsIntent(ConsentState value) { }

	[CompilerGenerated]
	public void set_UnityConsentStateAnalyticsIntent(ConsentState value) { }

	[CompilerGenerated]
	public void set_UnityIdentities(PlayerIdentity value) { }

}
