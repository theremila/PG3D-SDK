namespace Steamworks;

[CallbackIdentity(1223)]
public struct SteamNetworkingFakeIPResult_t
{
	public const int k_iCallback; //Field offset: 0x0
	public EResult m_eResult; //Field offset: 0x0
	public SteamNetworkingIdentity m_identity; //Field offset: 0x8
	public uint m_unIP; //Field offset: 0x18
	public UInt16[] m_unPorts; //Field offset: 0x20

}
