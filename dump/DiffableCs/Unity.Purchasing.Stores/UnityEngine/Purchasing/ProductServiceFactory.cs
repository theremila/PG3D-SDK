namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
internal class ProductServiceFactory : IProductServiceFactory
{
	[Nullable(2)]
	private static ProductServiceFactory s_Instance; //Field offset: 0x0
	[Nullable(new IL2CPP_TYPE_U1[] {1, 2, 1, 1, 1})]
	private readonly Dictionary<String, Func`2<IStoreWrapper, IProductService>> m_ProductServiceInstantiationByName; //Field offset: 0x10

	private ProductServiceFactory() { }

	private static void AddProductServiceDependencies(IStoreWrapper store, IDependencyInjectionService di) { }

	public override IProductService Create(IStoreWrapper store) { }

	private static AppleStoreExtendedProductService CreateAppleProductService(IStoreWrapper store) { }

	private static ProductService CreateGenericProductService(IStoreWrapper storeWrapper) { }

	internal static ProductServiceFactory Instance() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void ResetStaticsOnLoad() { }

}
