namespace HuaweiMobileServices.Game;

public interface IArchivesClient
{

	public ITask<Int32> LimitDetailsSize
	{
		 get { } //Length: 0
	}

	public ITask<Int32> LimitThumbnailSize
	{
		 get { } //Length: 0
	}

	public ITask<ArchiveSummary> AddArchive(ArchiveDetails paramArchiveDetails, ArchiveSummaryUpdate paramArchiveSummaryUpdate, bool paramBoolean) { }

	public ITask<Int32> get_LimitDetailsSize() { }

	public ITask<Int32> get_LimitThumbnailSize() { }

	public ITask<IList`1<ArchiveSummary>> GetArchiveSummaryList(bool paramBoolean) { }

	public ITask<AndroidBitmap> GetThumbnail(string paramString) { }

	public ITask<OperationResult> LoadArchiveDetails(ArchiveSummary paramArchiveSummary) { }

	public ITask<OperationResult> LoadArchiveDetails(ArchiveSummary paramArchiveSummary, int paramInt) { }

	public ITask<OperationResult> LoadArchiveDetails(string paramString, int paramInt) { }

	public ITask<OperationResult> LoadArchiveDetails(string paramString) { }

	public ITask<ArchiveSummary> ParseSummary(AndroidBundle paramBundle) { }

	public ITask<String> RemoveArchive(ArchiveSummary paramArchiveSummary) { }

	public void ShowArchiveListIntent(string title, bool allowAddBtn, bool allowDeleteBtn, int maxArchiv, Action<ArchiveSummary> selectedAction, Action<Boolean> addAction) { }

	public ITask<OperationResult> UpdateArchive(string paramString, ArchiveSummaryUpdate paramArchiveSummaryUpdate, ArchiveDetails paramArchiveDetails) { }

	public ITask<OperationResult> UpdateArchive(Archive paramArchive) { }

}
