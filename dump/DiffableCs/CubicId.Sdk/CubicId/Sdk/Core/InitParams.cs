namespace CubicId.Sdk.Core;

public struct InitParams
{
	public string projectName; //Field offset: 0x0
	public string deviceId; //Field offset: 0x8
	public bool internalSwitchWindow; //Field offset: 0x10
	public string apiUrl; //Field offset: 0x18
	public string sessionKey; //Field offset: 0x20
	public int uid; //Field offset: 0x28
	public SwitchAccountDelegate switchAccountDelegate; //Field offset: 0x30
	public PullSocialDataDelegate pullSocialDataDelegate; //Field offset: 0x38
	public ShowSwitchAccountDelegate showSwitchAccountDelegate; //Field offset: 0x40
	public GetAvatarIconDelegate<Sprite> getAvatarIconDelegate; //Field offset: 0x48
	public GetLinkUrlDelegate getLinkUrlDelegate; //Field offset: 0x50
	public Action onCloseAction; //Field offset: 0x58

}
