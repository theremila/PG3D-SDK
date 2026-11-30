namespace Xsolla.Auth;

public class DeviceInfo
{
	public DeviceType DeviceType; //Field offset: 0x10
	public string DeviceId; //Field offset: 0x18
	public string DeviceModel; //Field offset: 0x20
	public string DeviceName; //Field offset: 0x28

	public DeviceInfo() { }

}
