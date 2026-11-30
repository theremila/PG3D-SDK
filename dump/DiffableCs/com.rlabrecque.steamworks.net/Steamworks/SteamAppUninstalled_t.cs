namespace Steamworks;

[CallbackIdentity(3902)]
public struct SteamAppUninstalled_t
{
	public const int k_iCallback; //Field offset: 0x0
	public AppId_t m_nAppID; //Field offset: 0x0
	public int m_iInstallFolderIndex; //Field offset: 0x4

}
