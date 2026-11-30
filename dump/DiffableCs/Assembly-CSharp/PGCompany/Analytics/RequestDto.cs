namespace PGCompany.Analytics;

[Nullable(0)]
[NullableContext(2)]
internal sealed class RequestDto
{
	public string timestamp; //Field offset: 0x10
	public string device_os_version; //Field offset: 0x18
	public string device_model; //Field offset: 0x20
	public string app_version; //Field offset: 0x28
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	public DeviceIdDto[] device_ids; //Field offset: 0x30
	public string request_id; //Field offset: 0x38
	public bool limit_ad_tracking; //Field offset: 0x40
	public string customer_user_id; //Field offset: 0x48
	public string event_name; //Field offset: 0x50
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	public Dictionary<String, String> event_parameters; //Field offset: 0x58
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	public Dictionary<String, String> event_custom_parameters; //Field offset: 0x60

	public RequestDto() { }

}
