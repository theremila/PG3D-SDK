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
	private 丁丕三丟业丟七专不 _pointsContainer; //Field offset: 0x24
	private 丁丕三丟业丟七专不 _points1Container; //Field offset: 0x2C
	private 丁丕三丟业丟七专不 _completeResultContainer; //Field offset: 0x34
	private 丁丕三丟业丟七专不 _completeUtcTimeContainer; //Field offset: 0x3C
	private 丁丕三丟业丟七专不 _maxResetCountContainer; //Field offset: 0x44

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

	internal void set_CompleteResult(int 丞丟丟上七丗不下丐) { }

	public void set_CompleteUtcTime(int 丞丟丟上七丗不下丐) { }

	public void set_MaxResetCount(int 丞丟丟上七丗不下丐) { }

	public void set_Points(int 丞丟丟上七丗不下丐) { }

	public void set_Points1(int 丞丟丟上七丗不下丐) { }

	internal void 丆业丟丛东丒丂丝丞(GMERewardConditionProgress 丈丟丌丞丕丛东丛丄) { }

	internal bool 三丝丗三丛丛业不丕(GMERewardConditionProgress 丈丟丌丞丕丛东丛丄) { }

}
