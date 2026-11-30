namespace UnityEngine.Purchasing;

public class ProductCatalog
{
	private static IProductCatalogImpl instance; //Field offset: 0x0
	public bool enableCodelessAutoInitialization; //Field offset: 0x10
	[SerializeField]
	private List<ProductCatalogItem> products; //Field offset: 0x18

	public ICollection<ProductCatalogItem> allProducts
	{
		 get { } //Length: 5
	}

	public ProductCatalog() { }

	public static ProductCatalog Deserialize(string catalogJSON) { }

	public static ProductCatalog FromTextAsset(TextAsset asset) { }

	public ICollection<ProductCatalogItem> get_allProducts() { }

	internal static void Initialize() { }

	public static void Initialize(IProductCatalogImpl productCatalogImpl) { }

	public static ProductCatalog LoadDefaultCatalog() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::SubsystemRegistration (4))]
	private static void ResetStaticsOnLoad() { }

}
