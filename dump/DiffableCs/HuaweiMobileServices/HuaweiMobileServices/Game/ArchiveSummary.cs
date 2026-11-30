namespace HuaweiMobileServices.Game;

public class ArchiveSummary : JavaObjectWrapper
{

	public override long ActiveTime
	{
		 get { } //Length: 103
	}

	public override long CurrentProgress
	{
		 get { } //Length: 103
	}

	public override string DescInfo
	{
		 get { } //Length: 87
	}

	public override string FileName
	{
		 get { } //Length: 87
	}

	public override Player GamePlayer
	{
		 get { } //Length: 103
	}

	public override GameSummary GameSummary
	{
		 get { } //Length: 103
	}

	public override string Id
	{
		 get { } //Length: 87
	}

	public override long RecentUpdateTime
	{
		 get { } //Length: 103
	}

	public override float ThumbnailRatio
	{
		 get { } //Length: 103
	}

	public ArchiveSummary(AndroidJavaObject javaObject) { }

	public override long get_ActiveTime() { }

	public override long get_CurrentProgress() { }

	public override string get_DescInfo() { }

	public override string get_FileName() { }

	public override Player get_GamePlayer() { }

	public override GameSummary get_GameSummary() { }

	public override string get_Id() { }

	public override long get_RecentUpdateTime() { }

	public override float get_ThumbnailRatio() { }

	public override bool HasThumbnail() { }

}
