namespace Rilisoft;

public class TechnicalCloudInfo
{
	internal const string TECHNICAL_CLOUD_INFO_STORAGER_KEY; //Field offset: 0x0
	[SerializeField]
	private float _inGameSeconds; //Field offset: 0x10
	[SerializeField]
	private int _sessionDayCount; //Field offset: 0x14
	[SerializeField]
	private int _totalInapps; //Field offset: 0x18
	[SerializeField]
	private List<String> m_playerIds; //Field offset: 0x20

	public float InGameSeconds
	{
		 get { } //Length: 6
		 set { } //Length: 6
	}

	public List<String> PlayerIds
	{
		 get { } //Length: 5
		 set { } //Length: 13
	}

	public int SessionDayCount
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public int TotalInapps
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public TechnicalCloudInfo() { }

	public float get_InGameSeconds() { }

	public List<String> get_PlayerIds() { }

	public int get_SessionDayCount() { }

	public int get_TotalInapps() { }

	public void set_InGameSeconds(float 丞丟丟上七丗不下丐) { }

	public void set_PlayerIds(List<String> 丞丟丟上七丗不下丐) { }

	public void set_SessionDayCount(int 丞丟丟上七丗不下丐) { }

	public void set_TotalInapps(int 丞丟丟上七丗不下丐) { }

}
