//Type is in global namespace

public class AGSSocialLeaderboardScore : IScore
{
	private readonly AGSScore score; //Field offset: 0x10
	[CompilerGenerated]
	private string <leaderboardID>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private long <value>k__BackingField; //Field offset: 0x20

	public override DateTime date
	{
		 get { } //Length: 138
	}

	public override string formattedValue
	{
		 get { } //Length: 19
	}

	public override string leaderboardID
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public override int rank
	{
		 get { } //Length: 18
	}

	public override string userID
	{
		 get { } //Length: 45
	}

	public override long value
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public AGSSocialLeaderboardScore(AGSScore score, AGSLeaderboard leaderboard) { }

	public AGSSocialLeaderboardScore() { }

	public override DateTime get_date() { }

	public override string get_formattedValue() { }

	[CompilerGenerated]
	public override string get_leaderboardID() { }

	public override int get_rank() { }

	public override string get_userID() { }

	[CompilerGenerated]
	public override long get_value() { }

	public override void ReportScore(Action<Boolean> callback) { }

	[CompilerGenerated]
	public override void set_leaderboardID(string value) { }

	[CompilerGenerated]
	public override void set_value(long value) { }

}
