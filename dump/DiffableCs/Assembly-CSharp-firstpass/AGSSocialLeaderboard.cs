//Type is in global namespace

public class AGSSocialLeaderboard : ILeaderboard
{
	private readonly AGSLeaderboard leaderboard; //Field offset: 0x10
	public long localPlayerScore; //Field offset: 0x18
	public int localPlayerRank; //Field offset: 0x20
	private TimeScope _timeScope; //Field offset: 0x24
	[CompilerGenerated]
	private string <id>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private UserScope <userScope>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Range <range>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private IScore[] <scores>k__BackingField; //Field offset: 0x40

	public override string id
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public override bool loading
	{
		 get { } //Length: 48
	}

	public override IScore localUserScore
	{
		 get { } //Length: 401
	}

	public override uint maxRange
	{
		 get { } //Length: 86
	}

	public override Range range
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public override IScore[] scores
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public override TimeScope timeScope
	{
		 get { } //Length: 4
		 set { } //Length: 716
	}

	public override string title
	{
		 get { } //Length: 19
	}

	public override UserScope userScope
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public AGSSocialLeaderboard(AGSLeaderboard leaderboard) { }

	public AGSSocialLeaderboard() { }

	[CompilerGenerated]
	public override string get_id() { }

	public override bool get_loading() { }

	public override IScore get_localUserScore() { }

	public override uint get_maxRange() { }

	[CompilerGenerated]
	public override Range get_range() { }

	[CompilerGenerated]
	public override IScore[] get_scores() { }

	public override TimeScope get_timeScope() { }

	public override string get_title() { }

	[CompilerGenerated]
	public override UserScope get_userScope() { }

	public override void LoadScores(Action<Boolean> callback) { }

	public bool ScoresAvailable() { }

	[CompilerGenerated]
	public override void set_id(string value) { }

	[CompilerGenerated]
	public override void set_range(Range value) { }

	[CompilerGenerated]
	public void set_scores(IScore[] value) { }

	public override void set_timeScope(TimeScope value) { }

	[CompilerGenerated]
	public override void set_userScope(UserScope value) { }

	public override void SetUserFilter(String[] userIDs) { }

}
