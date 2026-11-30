namespace Steamworks;

[CallbackIdentity(1104)]
public struct LeaderboardFindResult_t
{
	public const int k_iCallback; //Field offset: 0x0
	public SteamLeaderboard_t m_hSteamLeaderboard; //Field offset: 0x0
	public byte m_bLeaderboardFound; //Field offset: 0x8

}
