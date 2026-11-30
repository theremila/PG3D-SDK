namespace BestHTTP.Statistics;

public struct GeneralStatistics
{
	public StatisticsQueryFlags QueryFlags; //Field offset: 0x0
	public int Connections; //Field offset: 0x4
	public int ActiveConnections; //Field offset: 0x8
	public int FreeConnections; //Field offset: 0xC
	public int RecycledConnections; //Field offset: 0x10
	public int RequestsInQueue; //Field offset: 0x14
	public int CacheEntityCount; //Field offset: 0x18
	public ulong CacheSize; //Field offset: 0x20
	public int CookieCount; //Field offset: 0x28
	public uint CookieJarSize; //Field offset: 0x2C

}
