namespace PGCompany.GameModeEvents;

internal class GMERewardConditionProgress : ISerializationCallbackReceiver
{
	[SerializeField]
	private int _points; //Field offset: 0x10
	[SerializeField]
	private int _points1; //Field offset: 0x14
	[SerializeField]
	private int _сompleteResult; //Field offset: 0x18
	[SerializeField]
	private int _completeUtcTime; //Field offset: 0x1C
	[SerializeField]
	private int _maxResetCount; //Field offset: 0x20
	private 丑丑丗丂丝丗丕三专 _pointsContainer; //Field offset: 0x24
	private 丑丑丗丂丝丗丕三专 _points1Container; //Field offset: 0x2C
	private 丑丑丗丂丝丗丕三专 _completeResultContainer; //Field offset: 0x34
	private 丑丑丗丂丝丗丕三专 _completeUtcTimeContainer; //Field offset: 0x3C
	private 丑丑丗丂丝丗丕三专 _maxResetCountContainer; //Field offset: 0x44

	internal int CompleteResult
	{
		internal get { } //Length: 11
		internal set { } //Length: 69
	}

	public int CompleteUtcTime
	{
		 get { } //Length: 11
		 set { } //Length: 69
	}

	public int MaxResetCount
	{
		 get { } //Length: 11
		 set { } //Length: 69
	}

	public int Points
	{
		 get { } //Length: 11
		 set { } //Length: 69
	}

	public int Points1
	{
		 get { } //Length: 11
		 set { } //Length: 69
	}

	public GMERewardConditionProgress() { }

	internal int get_CompleteResult() { }

	public int get_CompleteUtcTime() { }

	public int get_MaxResetCount() { }

	public int get_Points() { }

	public int get_Points1() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	internal void set_CompleteResult(int 丞丟丙丅下万丒丙七) { }

	public void set_CompleteUtcTime(int 丞丟丙丅下万丒丙七) { }

	public void set_MaxResetCount(int 丞丟丙丅下万丒丙七) { }

	public void set_Points(int 丞丟丙丅下万丒丙七) { }

	public void set_Points1(int 丞丟丙丅下万丒丙七) { }

	internal void 丅丅丏丅丆丁下丁一(GMERewardConditionProgress 丈丞上万丈丁东专丐) { }

	internal bool 丟丏丁丅丅东三下丞(GMERewardConditionProgress 丈丞上万丈丁东专丐) { }

}
