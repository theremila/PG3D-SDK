namespace System.Net.Configuration;

public sealed class SettingsSection : ConfigurationSection
{

	public HttpListenerElement HttpListener
	{
		 get { } //Length: 44
	}

	public HttpWebRequestElement HttpWebRequest
	{
		 get { } //Length: 44
	}

	public Ipv6Element Ipv6
	{
		 get { } //Length: 44
	}

	public PerformanceCountersElement PerformanceCounters
	{
		 get { } //Length: 44
	}

	protected virtual ConfigurationPropertyCollection Properties
	{
		 get { } //Length: 44
	}

	public ServicePointManagerElement ServicePointManager
	{
		 get { } //Length: 44
	}

	public SocketElement Socket
	{
		 get { } //Length: 44
	}

	public WebProxyScriptElement WebProxyScript
	{
		 get { } //Length: 44
	}

	public WebUtilityElement WebUtility
	{
		 get { } //Length: 44
	}

	public WindowsAuthenticationElement WindowsAuthentication
	{
		 get { } //Length: 44
	}

	public SettingsSection() { }

	public HttpListenerElement get_HttpListener() { }

	public HttpWebRequestElement get_HttpWebRequest() { }

	public Ipv6Element get_Ipv6() { }

	public PerformanceCountersElement get_PerformanceCounters() { }

	protected virtual ConfigurationPropertyCollection get_Properties() { }

	public ServicePointManagerElement get_ServicePointManager() { }

	public SocketElement get_Socket() { }

	public WebProxyScriptElement get_WebProxyScript() { }

	public WebUtilityElement get_WebUtility() { }

	public WindowsAuthenticationElement get_WindowsAuthentication() { }

}
