namespace Steamworks;

[CallbackIdentity(5211)]
public struct RequestPlayersForGameProgressCallback_t
{
	public const int k_iCallback; //Field offset: 0x0
	public EResult m_eResult; //Field offset: 0x0
	public ulong m_ullSearchID; //Field offset: 0x8

}
