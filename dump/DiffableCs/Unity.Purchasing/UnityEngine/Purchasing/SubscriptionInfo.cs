namespace UnityEngine.Purchasing;

public class SubscriptionInfo
{
	private readonly Result m_IsFreeTrial; //Field offset: 0x10
	private readonly Result m_IsAutoRenewingSubscription; //Field offset: 0x14
	private readonly bool m_IsAutoRenewingProduct; //Field offset: 0x18
	private readonly Result m_IsIntroductoryPricePeriod; //Field offset: 0x1C
	private readonly string m_ProductId; //Field offset: 0x20
	private readonly DateTime m_PurchaseDate; //Field offset: 0x28
	private readonly DateTime m_SubscriptionExpireDate; //Field offset: 0x30
	private readonly DateTime m_SubscriptionCancelDate; //Field offset: 0x38
	internal readonly string m_SubscriptionRenewalProductId; //Field offset: 0x40
	private readonly string m_IntroductoryPrice; //Field offset: 0x48
	private readonly TimeSpan m_IntroductoryPricePeriod; //Field offset: 0x50
	private readonly long m_IntroductoryPriceCycles; //Field offset: 0x58
	private readonly TimeSpan m_FreeTrialPeriod; //Field offset: 0x60
	private readonly TimeSpan m_SubscriptionPeriod; //Field offset: 0x68
	private readonly string m_FreeTrialPeriodString; //Field offset: 0x70
	private readonly string m_SKUDetails; //Field offset: 0x78
	private readonly bool m_SupportsTimeBasedFields; //Field offset: 0x80
	private readonly Result m_IsAutoRenewCancelled; //Field offset: 0x84

	public SubscriptionInfo(AppleInAppPurchaseReceipt r, string introJson) { }

	internal SubscriptionInfo(IAppleTransactionSubscriptionInfo transactionSubscriptionInfo, string introJson, string productId) { }

	public SubscriptionInfo(string skuDetails, bool isAutoRenewing, DateTime purchaseDate, bool isFreeTrial, bool hasIntroductoryPriceTrial, bool purchaseHistorySupported, string updateMetadata) { }

	private static TimeSpan AccumulateIntroductoryDuration(TimeSpanUnits units, long cycles) { }

	private static double ComputeExtraTime(string metadata, double newSKUPeriodInSeconds) { }

	private static TimeSpan ComputePeriodTimeSpan(TimeSpanUnits units) { }

	public DateTime GetExpireDate() { }

	public Result IsCancelled() { }

	public Result IsExpired() { }

	public Result IsFreeTrial() { }

	public Result IsSubscribed() { }

	private static DateTime NextBillingDate(DateTime billingBeginDate, TimeSpanUnits units) { }

	private static TimeSpanUnits ParsePeriodTimeSpanUnits(string timeSpan) { }

	private static TimeSpan ParseTimeSpan(string periodString) { }

	private static ValueTuple<String, TimeSpan, Int64> TryParseAppleIntroOffer(string introJson) { }

}
