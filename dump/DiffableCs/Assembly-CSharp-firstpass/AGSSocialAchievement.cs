//Type is in global namespace

public class AGSSocialAchievement : IAchievement, IAchievementDescription
{
	public readonly AGSAchievement achievement; //Field offset: 0x10
	[CompilerGenerated]
	private string <id>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private double <percentCompleted>k__BackingField; //Field offset: 0x20

	public override string achievedDescription
	{
		 get { } //Length: 27
	}

	public override bool completed
	{
		 get { } //Length: 27
	}

	public override bool hidden
	{
		 get { } //Length: 27
	}

	public override string id
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public override Texture2D image
	{
		 get { } //Length: 86
	}

	public override DateTime lastReportedDate
	{
		 get { } //Length: 27
	}

	public override double percentCompleted
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public override int points
	{
		 get { } //Length: 26
	}

	public override string title
	{
		 get { } //Length: 27
	}

	public override string unachievedDescription
	{
		 get { } //Length: 27
	}

	public AGSSocialAchievement(AGSAchievement achievement) { }

	public AGSSocialAchievement() { }

	public override string get_achievedDescription() { }

	public override bool get_completed() { }

	public override bool get_hidden() { }

	[CompilerGenerated]
	public override string get_id() { }

	public override Texture2D get_image() { }

	public override DateTime get_lastReportedDate() { }

	[CompilerGenerated]
	public override double get_percentCompleted() { }

	public override int get_points() { }

	public override string get_title() { }

	public override string get_unachievedDescription() { }

	public override void ReportProgress(Action<Boolean> callback) { }

	[CompilerGenerated]
	public override void set_id(string value) { }

	[CompilerGenerated]
	public override void set_percentCompleted(double value) { }

}
