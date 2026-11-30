namespace UnityEngine.Purchasing;

internal class JSONSerializer
{

	private static string BuildPurchaseFailureDescriptionMessage(Dictionary<String, Object> dic) { }

	private static Dictionary<String, Dictionary`2<String, Object>> BuildSk2ProductDetailsLookup(Dictionary<String, Object> root) { }

	private static Dictionary<String, Dictionary`2<String, Object>> BuildSk2ProductsLookup(Dictionary<String, Object> root) { }

	public static PurchaseFailureDescription DeserializeFailureReason(string json, IProductCache productCache) { }

	public static Dictionary<String, Dictionary`2<String, Object>> DeserializeFetchedPurchases(string json) { }

	private static ProductMetadata DeserializeMetadata(Dictionary<String, Object> data) { }

	public static List<ProductDescription> DeserializeProductDescriptions(string json) { }

	public static List<ProductDescription> DeserializeProductDescriptionsFromFetchProductsSk2(string json) { }

	public static Dictionary<String, String> DeserializeProductDetailsSK1(string json) { }

	public static Dictionary<String, String> DeserializeProductDetailsSK2(string json) { }

	public static Dictionary<String, Object> DeserializePurchaseDetails(string purchaseDetailJson) { }

	private static Dictionary<String, Object> EncodeProductDef(ProductDefinition product) { }

	public static string MergeProductsJson(string previousJson, string currentJson) { }

	private static void MergeSk1Products(List<Object> previousList, List<Object> currentList) { }

	private static void MergeSk2ProductDetails(Dictionary<String, Object> previousRoot, Dictionary<String, Object> currentRoot) { }

	private static void MergeSk2Products(Dictionary<String, Object> previousRoot, Dictionary<String, Object> currentRoot) { }

	public static string SerializeProductDef(ProductDefinition product) { }

	public static string SerializeProductDefs(IEnumerable<ProductDefinition> products) { }

	private static List<ProductDescription> TryDeserializeProductDescriptionsFromFetchProductsSk2(string json) { }

	private static Dictionary<String, String> TryDeserializeProductDetailsSK1(string json) { }

}
