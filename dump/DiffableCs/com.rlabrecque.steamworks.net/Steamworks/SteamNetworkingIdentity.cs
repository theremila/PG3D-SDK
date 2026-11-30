namespace Steamworks;

public struct SteamNetworkingIdentity : IEquatable<SteamNetworkingIdentity>
{
	public const int k_cchMaxString; //Field offset: 0x0
	public const int k_cchMaxGenericString; //Field offset: 0x0
	public const int k_cchMaxXboxPairwiseID; //Field offset: 0x0
	public const int k_cbMaxGenericBytes; //Field offset: 0x0
	public ESteamNetworkingIdentityType m_eType; //Field offset: 0x0
	private int m_cbSize; //Field offset: 0x4
	private UInt32[] m_reserved; //Field offset: 0x8

	public void Clear() { }

	public override bool Equals(SteamNetworkingIdentity x) { }

	public ESteamNetworkingFakeIPType GetFakeIPType() { }

	public Byte[] GetGenericBytes(out int cbLen) { }

	public string GetGenericString() { }

	public SteamNetworkingIPAddr GetIPAddr() { }

	public uint GetIPv4() { }

	public ulong GetPSNID() { }

	public ulong GetStadiaID() { }

	public CSteamID GetSteamID() { }

	public ulong GetSteamID64() { }

	public string GetXboxPairwiseID() { }

	public bool IsFakeIP() { }

	public bool IsInvalid() { }

	public bool IsLocalHost() { }

	public bool ParseString(string pszStr) { }

	public bool SetGenericBytes(Byte[] data, uint cbLen) { }

	public bool SetGenericString(string pszString) { }

	public void SetIPAddr(SteamNetworkingIPAddr addr) { }

	public void SetIPv4Addr(uint nIPv4, ushort nPort) { }

	public void SetLocalHost() { }

	public void SetPSNID(ulong id) { }

	public void SetStadiaID(ulong id) { }

	public void SetSteamID(CSteamID steamID) { }

	public void SetSteamID64(ulong steamID) { }

	public bool SetXboxPairwiseID(string pszString) { }

	public void ToString(out string buf) { }

}
