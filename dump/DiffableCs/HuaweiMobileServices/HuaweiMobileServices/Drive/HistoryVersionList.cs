namespace HuaweiMobileServices.Drive;

public class HistoryVersionList : JavaObjectWrapper
{

	public HistoryVersionList(AndroidJavaObject javaObject) { }

	public HistoryVersionList() { }

	public HistoryVersion Clone() { }

	public string GetCategory() { }

	public IList<HistoryVersion> GetHistoryVersion() { }

	public string GetNextCursor() { }

	public HistoryVersion Set(string var1, AndroidJavaObject var2) { }

	public HistoryVersion SetCategory(string var1) { }

	public IList<HistoryVersion> SetHistoryVersion(IList<HistoryVersion> historyVersions) { }

	public HistoryVersionList SetNextCursor(string nextCursor) { }

}
