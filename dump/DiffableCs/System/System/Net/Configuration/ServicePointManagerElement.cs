namespace System.Net.Configuration;

public sealed class ServicePointManagerElement : ConfigurationElement
{

	public bool CheckCertificateName
	{
		 get { } //Length: 44
		 set { } //Length: 44
	}

	public bool CheckCertificateRevocationList
	{
		 get { } //Length: 44
		 set { } //Length: 44
	}

	public int DnsRefreshTimeout
	{
		 get { } //Length: 44
		 set { } //Length: 44
	}

	public bool EnableDnsRoundRobin
	{
		 get { } //Length: 44
		 set { } //Length: 44
	}

	public EncryptionPolicy EncryptionPolicy
	{
		 get { } //Length: 44
		 set { } //Length: 44
	}

	public bool Expect100Continue
	{
		 get { } //Length: 44
		 set { } //Length: 44
	}

	protected virtual ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 44
	}

	public bool UseNagleAlgorithm
	{
		 get { } //Length: 44
		 set { } //Length: 44
	}

	public ServicePointManagerElement() { }

	public bool get_CheckCertificateName() { }

	public bool get_CheckCertificateRevocationList() { }

	public int get_DnsRefreshTimeout() { }

	public bool get_EnableDnsRoundRobin() { }

	public EncryptionPolicy get_EncryptionPolicy() { }

	public bool get_Expect100Continue() { }

	protected virtual ConfigurationPropertyCollection get_Properties() { }

	public bool get_UseNagleAlgorithm() { }

	protected virtual void PostDeserialize() { }

	public void set_CheckCertificateName(bool value) { }

	public void set_CheckCertificateRevocationList(bool value) { }

	public void set_DnsRefreshTimeout(int value) { }

	public void set_EnableDnsRoundRobin(bool value) { }

	public void set_EncryptionPolicy(EncryptionPolicy value) { }

	public void set_Expect100Continue(bool value) { }

	public void set_UseNagleAlgorithm(bool value) { }

}
