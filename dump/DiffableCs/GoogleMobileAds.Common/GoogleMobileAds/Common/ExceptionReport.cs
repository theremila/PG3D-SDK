namespace GoogleMobileAds.Common;

public class ExceptionReport
{
	public string time_msec; //Field offset: 0x10
	public bool trapped; //Field offset: 0x18
	public string name; //Field offset: 0x20
	public string exception_class; //Field offset: 0x28
	public string top_exception; //Field offset: 0x30
	public string stacktrace; //Field offset: 0x38
	public string stacktrace_hash; //Field offset: 0x40
	public string session_id; //Field offset: 0x48
	public string app_id; //Field offset: 0x50
	public string app_version_name; //Field offset: 0x58
	public string platform; //Field offset: 0x60
	public string unity_version; //Field offset: 0x68
	public string os_version; //Field offset: 0x70
	public string device_model; //Field offset: 0x78
	public string country; //Field offset: 0x80
	public int total_cpu; //Field offset: 0x88
	public string total_memory_bytes; //Field offset: 0x90
	public string network_type; //Field offset: 0x98
	public string orientation; //Field offset: 0xA0

	public ExceptionReport() { }

}
