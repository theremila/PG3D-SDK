namespace System.Net.Configuration;

public sealed class FtpCachePolicyElement : ConfigurationElement
{

	public RequestCacheLevel PolicyLevel
	{
		 get { } //Length: 44
		 set { } //Length: 44
	}

	protected virtual ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 44
	}

	public FtpCachePolicyElement() { }

	protected virtual void DeserializeElement(XmlReader reader, bool serializeCollectionKey) { }

	public RequestCacheLevel get_PolicyLevel() { }

	protected virtual ConfigurationPropertyCollection get_Properties() { }

	protected virtual void Reset(ConfigurationElement parentElement) { }

	public void set_PolicyLevel(RequestCacheLevel value) { }

}
