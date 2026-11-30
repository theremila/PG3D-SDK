namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
internal class StoreServiceFactory : IStoreServiceFactory
{
	[Nullable(2)]
	private static StoreServiceFactory s_Instance; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {1, 2, 1, 1, 1, 1})]
	private readonly Dictionary<String, Func`3<IRetryPolicy, IStoreWrapper, IStoreService>> m_StoreServiceInstantiationByName; //Field offset: 0x10

	private StoreServiceFactory() { }

	private static void AddStoreServiceDependencies(IDependencyInjectionService di, IRetryPolicy retryPolicy, IStoreWrapper store) { }

	public override IStoreService Create(IStoreWrapper store, IRetryPolicy retryPolicy) { }

	private static AppleStoreExtendedService CreateAppleStoreService(IRetryPolicy retryPolicy, IStoreWrapper store) { }

	private static StoreService CreateGenericStoreService(IRetryPolicy retryPolicy, IStoreWrapper storeWrapper) { }

	private static GooglePlayStoreExtendedService CreateGoogleStoreService(IRetryPolicy retryPolicy, IStoreWrapper store) { }

	private static PaymentProvidersExtendedService CreatePaymentProvidersStoreService(IRetryPolicy retryPolicy, IStoreWrapper store) { }

	internal static StoreServiceFactory Instance() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void ResetStaticsOnLoad() { }

}
