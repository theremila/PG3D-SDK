namespace UnityEngine.Purchasing.LiveContentAdapterService;

internal class ConfigContentData
{
	public string id; //Field offset: 0x10
	public string path; //Field offset: 0x18
	public string contentHash; //Field offset: 0x20
	public long contentSize; //Field offset: 0x28
	public string content; //Field offset: 0x30
	public List<String> schemas; //Field offset: 0x38
	public List<String> variantTag; //Field offset: 0x40

	public ConfigContentData() { }

}
