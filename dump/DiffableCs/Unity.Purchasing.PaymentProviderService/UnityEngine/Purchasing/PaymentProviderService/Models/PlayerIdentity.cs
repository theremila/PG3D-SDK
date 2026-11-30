namespace UnityEngine.Purchasing.PaymentProviderService.Models;

[DataContract(Name = "player-identity")]
[Preserve]
internal class PlayerIdentity
{
	[CompilerGenerated]
	private readonly string <UnityImpressionId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly string <UnityInstallationId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly string <UnityFid>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly string <UnityGaid>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly string <UnityGappid>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly string <UnityIdfa>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly string <UnityIdfv>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly string <UnityMegaSessionId>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private readonly string <SessionId>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly string <UnityConsentStateAdsIntent>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private readonly string <UnityConsentStateAnalyticsIntent>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private readonly string <UnityAnalyticsId>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private readonly string <UnityAppInstanceId>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private readonly string <UnityFirebaseSessionId>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private readonly string <UnityFirebaseAppId>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private readonly string <UnityIapSdkVersion>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	private readonly string <UnityEngineVersion>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	private readonly string <UnityApplicationVersion>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	private readonly string <UnityUserId>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private readonly DateTime <UnityInstallationTimestamp>k__BackingField; //Field offset: 0xA8

	[DataMember(Name = "session.id", EmitDefaultValue = False)]
	[Preserve]
	public string SessionId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "unity.analytics_id", EmitDefaultValue = False)]
	[Preserve]
	public string UnityAnalyticsId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "unity.app_instance_id", EmitDefaultValue = False)]
	[Preserve]
	public string UnityAppInstanceId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "unity.application_version", EmitDefaultValue = False)]
	[Preserve]
	public string UnityApplicationVersion
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[DataMember(Name = "unity.consent_state.ads_intent", EmitDefaultValue = False)]
	[Preserve]
	public string UnityConsentStateAdsIntent
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "unity.consent_state.analytics_intent", EmitDefaultValue = False)]
	[Preserve]
	public string UnityConsentStateAnalyticsIntent
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "unity.engine_version", EmitDefaultValue = False)]
	[Preserve]
	public string UnityEngineVersion
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[DataMember(Name = "unity.fid", EmitDefaultValue = False)]
	[Preserve]
	public string UnityFid
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "unity.firebase_app_id", EmitDefaultValue = False)]
	[Preserve]
	public string UnityFirebaseAppId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[DataMember(Name = "unity.firebase_session_id", EmitDefaultValue = False)]
	[Preserve]
	public string UnityFirebaseSessionId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "unity.gaid", EmitDefaultValue = False)]
	[Preserve]
	public string UnityGaid
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "unity.gappid", EmitDefaultValue = False)]
	[Preserve]
	public string UnityGappid
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "unity.iap_sdk_version", EmitDefaultValue = False)]
	[Preserve]
	public string UnityIapSdkVersion
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[DataMember(Name = "unity.idfa", EmitDefaultValue = False)]
	[Preserve]
	public string UnityIdfa
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "unity.idfv", EmitDefaultValue = False)]
	[Preserve]
	public string UnityIdfv
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "unity.impression_id", EmitDefaultValue = False)]
	[Preserve]
	public string UnityImpressionId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "unity.installation_id", EmitDefaultValue = False)]
	[Preserve]
	public string UnityInstallationId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "unity.installation_timestamp", EmitDefaultValue = False)]
	[Preserve]
	public DateTime UnityInstallationTimestamp
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[DataMember(Name = "unity.mega_session_id", EmitDefaultValue = False)]
	[Preserve]
	public string UnityMegaSessionId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[DataMember(Name = "unity.user_id", EmitDefaultValue = False)]
	[Preserve]
	public string UnityUserId
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	[Preserve]
	public PlayerIdentity(string unityImpressionId = null, string unityInstallationId = null, string unityFid = null, string unityGaid = null, string unityGappid = null, string unityIdfa = null, string unityIdfv = null, string unityMegaSessionId = null, string sessionId = null, string unityConsentStateAdsIntent = null, string unityConsentStateAnalyticsIntent = null, string unityAnalyticsId = null, string unityAppInstanceId = null, string unityFirebaseSessionId = null, string unityFirebaseAppId = null, string unityIapSdkVersion = null, string unityEngineVersion = null, string unityApplicationVersion = null, string unityUserId = null, DateTime unityInstallationTimestamp = null) { }

	[CompilerGenerated]
	public string get_SessionId() { }

	[CompilerGenerated]
	public string get_UnityAnalyticsId() { }

	[CompilerGenerated]
	public string get_UnityAppInstanceId() { }

	[CompilerGenerated]
	public string get_UnityApplicationVersion() { }

	[CompilerGenerated]
	public string get_UnityConsentStateAdsIntent() { }

	[CompilerGenerated]
	public string get_UnityConsentStateAnalyticsIntent() { }

	[CompilerGenerated]
	public string get_UnityEngineVersion() { }

	[CompilerGenerated]
	public string get_UnityFid() { }

	[CompilerGenerated]
	public string get_UnityFirebaseAppId() { }

	[CompilerGenerated]
	public string get_UnityFirebaseSessionId() { }

	[CompilerGenerated]
	public string get_UnityGaid() { }

	[CompilerGenerated]
	public string get_UnityGappid() { }

	[CompilerGenerated]
	public string get_UnityIapSdkVersion() { }

	[CompilerGenerated]
	public string get_UnityIdfa() { }

	[CompilerGenerated]
	public string get_UnityIdfv() { }

	[CompilerGenerated]
	public string get_UnityImpressionId() { }

	[CompilerGenerated]
	public string get_UnityInstallationId() { }

	[CompilerGenerated]
	public DateTime get_UnityInstallationTimestamp() { }

	[CompilerGenerated]
	public string get_UnityMegaSessionId() { }

	[CompilerGenerated]
	public string get_UnityUserId() { }

}
