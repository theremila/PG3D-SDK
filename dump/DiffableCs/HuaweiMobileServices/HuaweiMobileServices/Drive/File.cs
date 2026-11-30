namespace HuaweiMobileServices.Drive;

public class File : JavaObjectWrapper
{
	internal class Capabilities : JavaObjectWrapper
	{

		public Capabilities(AndroidJavaObject javaObject) { }

		public Capabilities() { }

	}

	internal class ContentExtras : JavaObjectWrapper
	{
		internal class Thumbnail : JavaObjectWrapper
		{

			public Thumbnail(AndroidJavaObject javaObject) { }

			public Thumbnail() { }

			public Thumbnail SetContent(string var1) { }

			public Thumbnail SetMimeType(string var1) { }

			public Thumbnail SetThumbnailPublic(bool var1) { }

		}


		public ContentExtras(AndroidJavaObject javaObject) { }

		public ContentExtras() { }

		public ContentExtras SetThumbnail(Thumbnail var1) { }

	}


	public File(AndroidJavaObject javaObject) { }

	public File() { }

	public IMap<String, String> GetAppSettings() { }

	public string GetCategory() { }

	public string GetContentDownloadLink() { }

	public ContentExtras GetContentExtras() { }

	public string GetContentVersion() { }

	public string GetDescription() { }

	public bool GetDirectlyRecycled() { }

	public bool GetEditedByMe() { }

	public bool GetExistThumbnail() { }

	public bool getFavorite() { }

	public string GetFileName() { }

	public string GetFileSuffix() { }

	public string GetFullFileSuffix() { }

	public bool GetHasShared() { }

	public string GetIconDownloadLink() { }

	public string GetId() { }

	public bool GetIsAppAuthorized() { }

	public User GetLastEditor() { }

	public string GetLastHistoryVersionId() { }

	public string GetMimeType() { }

	public Nullable<Int64> GetOccupiedSpace() { }

	public string GetOnLineViewLink() { }

	public string GetOriginalFilename() { }

	public bool GetOwnedByMe() { }

	public IList<String> GetParentFolder() { }

	public Dictionary<String, String> GetProperties() { }

	public bool GetRecycled() { }

	public User GetRecyclingUser() { }

	public string GetSha256() { }

	public User GetSharer() { }

	public long GetSize() { }

	public string GetSmallThumbnailDownloadLink() { }

	public string GetThumbnailDownloadLink() { }

	public Nullable<Int64> GetThumbnailVersion() { }

	public long GetVersion() { }

	public bool GetWriterHasCopyPermission() { }

	public bool GetWritersHasSharePermission() { }

	public File SetAppSettings(IMap<String, String> var1) { }

	public File SetCategory(string var1) { }

	public File SetContentDownloadLink(string var1) { }

	public File SetContentExtras(ContentExtras contentExtras) { }

	public File SetContentVersion(string var1) { }

	public File SetDescription(string var1) { }

	public File SetDirectlyRecycled(bool var1) { }

	public File SetEditedByMe(bool var1) { }

	public File SetExistThumbnail(bool var1) { }

	public File SetFavorite(bool var1) { }

	public File SetFileName(string var1) { }

	public File SetFileSuffix(string var1) { }

	public File SetFullFileSuffix(string var1) { }

	public File SetHasShared(bool var1) { }

	public File SetIconDownloadLink(string var1) { }

	public File SetId(string var1) { }

	public File SetIsAppAuthorized(bool var1) { }

	public File SetLastEditor(User var1) { }

	public File SetLastHistoryVersionId(string var1) { }

	public File SetMimeType(string var1) { }

	public File SetOccupiedSpace(long var1) { }

	public File SetOnLineViewLink(string var1) { }

	public File SetOriginalFilename(string var1) { }

	public File SetOwnedByMe(bool var1) { }

	public File SetParentFolder(AndroidJavaObject var1) { }

	public File SetProperties(Dictionary<String, String> var1) { }

	public File SetRecycled(bool var1) { }

	public File SetRecyclingUser(User var1) { }

	public File SetSha256(string var1) { }

	public File SetSharer(User var1) { }

	public File SetSize(long var1) { }

	public File SetSmallThumbnailDownloadLink(string var1) { }

	public File SetThumbnailDownloadLink(string var1) { }

	public File SetThumbnailVersion(long var1) { }

	public File SetVersion(long var1) { }

	public File SetWriterHasCopyPermission(bool var1) { }

	public File SetWritersHasSharePermission(bool var1) { }

}
