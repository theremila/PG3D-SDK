namespace HuaweiMobileServices.Game;

public class Achievement : JavaObjectWrapper
{
	public const int STATE_REACHED; //Field offset: 0x0
	public const int STATE_VISUALIZED; //Field offset: 0x0
	public const int STATE_UN_DISPLAY; //Field offset: 0x0
	public const int TYPE_NORMAL; //Field offset: 0x0
	public const int TYPE_GROW_ABLE; //Field offset: 0x0

	public override int AllSteps
	{
		 get { } //Length: 103
	}

	public override string DescInfo
	{
		 get { } //Length: 87
	}

	public override string DisplayName
	{
		 get { } //Length: 87
	}

	public override Player GamePlayer
	{
		 get { } //Length: 103
	}

	public override string Id
	{
		 get { } //Length: 87
	}

	public override string LocaleAllSteps
	{
		 get { } //Length: 87
	}

	public override string LocaleReachedSteps
	{
		 get { } //Length: 87
	}

	public override int ReachedSteps
	{
		 get { } //Length: 103
	}

	public override string ReachedThumbnailUri
	{
		 get { } //Length: 87
	}

	public override long RecentUpdateTime
	{
		 get { } //Length: 103
	}

	public override int State
	{
		 get { } //Length: 103
	}

	public override int Type
	{
		 get { } //Length: 103
	}

	public override string VisualizedThumbnailUri
	{
		 get { } //Length: 87
	}

	public Achievement(AndroidJavaObject javaObject) { }

	public override int get_AllSteps() { }

	public override string get_DescInfo() { }

	public override string get_DisplayName() { }

	public override Player get_GamePlayer() { }

	public override string get_Id() { }

	public override string get_LocaleAllSteps() { }

	public override string get_LocaleReachedSteps() { }

	public override int get_ReachedSteps() { }

	public override string get_ReachedThumbnailUri() { }

	public override long get_RecentUpdateTime() { }

	public override int get_State() { }

	public override int get_Type() { }

	public override string get_VisualizedThumbnailUri() { }

}
