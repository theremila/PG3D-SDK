namespace ExitGames.Client.DemoParticle;

public class TimeKeeper
{
	private int lastExecutionTime; //Field offset: 0x10
	private bool shouldExecute; //Field offset: 0x14
	[CompilerGenerated]
	private int <Interval>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <IsEnabled>k__BackingField; //Field offset: 0x1C

	public int Interval
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool ShouldExecute
	{
		 get { } //Length: 59
		 set { } //Length: 4
	}

	public TimeKeeper(int interval) { }

	[CompilerGenerated]
	public int get_Interval() { }

	[CompilerGenerated]
	public bool get_IsEnabled() { }

	public bool get_ShouldExecute() { }

	public void Reset() { }

	[CompilerGenerated]
	public void set_Interval(int value) { }

	[CompilerGenerated]
	public void set_IsEnabled(bool value) { }

	public void set_ShouldExecute(bool value) { }

}
