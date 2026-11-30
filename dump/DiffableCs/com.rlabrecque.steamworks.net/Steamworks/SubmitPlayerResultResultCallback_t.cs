namespace Steamworks;

[CallbackIdentity(5214)]
public struct SubmitPlayerResultResultCallback_t
{
	public const int k_iCallback; //Field offset: 0x0
	public EResult m_eResult; //Field offset: 0x0
	public ulong ullUniqueGameID; //Field offset: 0x8
	public CSteamID steamIDPlayer; //Field offset: 0x10

}
