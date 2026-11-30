namespace UnityEngine.Purchasing.Utils;

internal class GooglePurchaseBuilder : IGooglePurchaseBuilder
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<AndroidJavaObject, Boolean> <>9__7_1; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <TryFindAllProductDetails>b__7_1(AndroidJavaObject productDetail) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public IEnumerable<AndroidJavaObject> productDetails; //Field offset: 0x10
		public GooglePurchaseBuilder <>4__this; //Field offset: 0x18

		public <>c__DisplayClass7_0() { }

		internal AndroidJavaObject <TryFindAllProductDetails>b__0(string sku) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_1
	{
		public string sku; //Field offset: 0x10
		public <>c__DisplayClass7_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass7_1() { }

		internal bool <TryFindAllProductDetails>b__2(AndroidJavaObject productDetail) { }

	}

	private readonly IGoogleCachedQueryProductDetailsService m_CachedQueryProductDetailsService; //Field offset: 0x10
	private readonly ILogger m_Logger; //Field offset: 0x18
	private readonly IGoogleProductDetailsReader m_ProductDetailsReader; //Field offset: 0x20

	[Preserve]
	internal GooglePurchaseBuilder(IGoogleCachedQueryProductDetailsService cachedQueryProductDetailsService, ILogger logger, IGoogleProductDetailsReader productDetailsReader) { }

	public IGooglePurchase BuildPurchase(AndroidJavaObject purchase) { }

	public override IEnumerable<IGooglePurchase> BuildPurchases(IEnumerable<AndroidJavaObject> purchases) { }

	private void LogWarningForException(Exception exception) { }

	internal IEnumerable<AndroidJavaObject> TryFindAllProductDetails(IEnumerable<String> skus, IEnumerable<AndroidJavaObject> productDetails) { }

}
