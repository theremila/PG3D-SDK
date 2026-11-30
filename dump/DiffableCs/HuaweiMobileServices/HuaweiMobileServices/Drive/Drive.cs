namespace HuaweiMobileServices.Drive;

public class Drive : JavaObjectWrapper
{
	internal class About : JavaObjectWrapper
	{
		internal class Get : DriveRequest<About>
		{

			public Get(AndroidJavaObject javaObject) { }

			public About Execute() { }

			public Get Set(string var1, AndroidJavaObject var2) { }

			public Get SetFields(string var1) { }

			public Get SetForm(string var1) { }

			public Get SetPrettyPrint(bool var1) { }

			public Get SetQuotaId(string var1) { }

		}


		public About(AndroidJavaObject javaObject) { }

		public Get get() { }

	}

	internal class Builder : JavaObjectWrapper
	{

		public Builder(AndroidJavaObject javaObject) { }

		public Builder(DriveCredential credential) { }

		public Drive Build() { }

	}

	internal class Changes : JavaObjectWrapper
	{
		internal class GetStartCursor : DriveRequest<StartCursor>
		{

			public GetStartCursor(AndroidJavaObject javaObject) { }

			public StartCursor Execute() { }

			public StartCursor Set(string var1, AndroidJavaObject var2) { }

			public StartCursor SetFields(string var1) { }

			public StartCursor SetForm(string var1) { }

			public StartCursor SetPrettyPrint(bool var1) { }

			public StartCursor SetQuotaId(string var1) { }

		}

		internal class List : DriveRequest<ChangeList>
		{

			public List(AndroidJavaObject javaObject) { }

			public ChangeList Execute() { }

			public string GetContainers() { }

			public string GetCursor() { }

			public bool GetIncludeDeleted() { }

			public int GetPageSize() { }

			public bool IsIncludeDeleted() { }

			public List Set(string var1, AndroidJavaObject var2) { }

			public List SetContainers(string var1) { }

			public List SetCursor(string var1) { }

			public List SetFields(string var1) { }

			public List SetForm(string var1) { }

			public List SetIncludeDeleted(bool var1) { }

			public List SetPageSize(int var1) { }

			public List SetPrettyPrint(bool var1) { }

			public List SetQuotaId(string var1) { }

		}

		internal class Subscribe : DriveRequest<Channel>
		{

			public Subscribe(AndroidJavaObject javaObject) { }

			public Channel Execute() { }

			public string GetContainers() { }

			public string GetCursor() { }

			public bool GetIncludeDeleted() { }

			public int GetPageSize() { }

			public bool IsIncludeDeleted() { }

			public Subscribe Set(string var1, AndroidJavaObject var2) { }

			public Subscribe SetContainers(string var1) { }

			public Subscribe SetCursor(string var1) { }

			public Subscribe SetFields(string var1) { }

			public Subscribe SetForm(string var1) { }

			public Subscribe SetIncludeDeleted(bool var1) { }

			public Subscribe SetPageSize(int var1) { }

			public Subscribe SetPrettyPrint(bool var1) { }

			public Subscribe SetQuotaId(string var1) { }

		}


		public Changes(AndroidJavaObject javaObject) { }

		public GetStartCursor getStartCursor() { }

		public List list(string var1) { }

		public Subscribe subscribe(string var1, Channel var2) { }

	}

	internal class Channels : JavaObjectWrapper
	{
		internal class Stop : DriveRequest<Void>
		{

			public Stop(AndroidJavaObject javaObject) { }

			public void Execute() { }

			public Stop Set(string var1, AndroidJavaObject var2) { }

			public Stop SetFields(string var1) { }

			public Stop SetForm(string var1) { }

			public Stop SetPrettyPrint(bool var1) { }

			public Stop SetQuotaId(string var1) { }

		}


		public Channels(AndroidJavaObject javaObject) { }

		public Stop stop(Channel var1) { }

	}

	internal class Comments : JavaObjectWrapper
	{
		internal class Create : DriveRequest<Comment>
		{

			public Create(AndroidJavaObject javaObject) { }

			public Comment Execute() { }

			public string GetFileId() { }

			public Create Set(string var1, AndroidJavaObject var2) { }

			public Create SetFields(string var1) { }

			public Create SetFileId(string var1) { }

			public Create SetForm(string var1) { }

			public Create SetPrettyPrint(bool var1) { }

			public Create SetQuotaId(string var1) { }

		}

		internal class Delete : DriveRequest<Void>
		{

			public Delete(AndroidJavaObject javaObject) { }

			public void Execute() { }

			public Delete GetCommentId() { }

			public Delete GetFileId() { }

			public Delete Set(string var1, AndroidJavaObject var2) { }

			public Delete SetCommentId(string var1) { }

			public Delete SetFields(string var1) { }

			public Delete SetFileId(string var1) { }

			public Delete SetForm(string var1) { }

			public Delete SetPrettyPrint(bool var1) { }

			public Delete SetQuotaId(string var1) { }

		}

		internal class Get : DriveRequest<Comment>
		{

			public Get(AndroidJavaObject javaObject) { }

			public Comment Execute() { }

			public string GetCommentId() { }

			public string GetFileId() { }

			public bool GetIncludeDeleted() { }

			public bool IsIncludeDeleted() { }

			public Get Set(string var1, AndroidJavaObject var2) { }

			public Get SetCommentId(string var1) { }

			public Get SetFileId(string var1) { }

			public Get SetForm(string var1) { }

			public Get SetIncludeDeleted(bool var1) { }

			public Get SetPrettyPrint(bool var1) { }

			public Get SetQuotaId(string var1) { }

		}

		internal class List : DriveRequest<CommentList>
		{

			public List(AndroidJavaObject javaObject) { }

			public CommentList Execute() { }

			public string GetCursor() { }

			public string GetFileId() { }

			public bool GetIncludeDeleted() { }

			public int GetPageSize() { }

			public string GetStartEditedTime() { }

			public bool IsIncludeDeleted() { }

			public List Set(string var1, AndroidJavaObject var2) { }

			public List SetCursor(string var1) { }

			public List SetFields(string var1) { }

			public List SetFileId(string var1) { }

			public List SetForm(string var1) { }

			public List SetIncludeDeleted(bool var1) { }

			public List SetPageSize(int var1) { }

			public List SetPrettyPrint(bool var1) { }

			public List SetQuotaId(string var1) { }

			public List SetStartEditedTime(string var1) { }

		}

		internal class Update : DriveRequest<Comment>
		{

			public Update(AndroidJavaObject javaObject) { }

			public Comment Execute() { }

			public string GetCommentId() { }

			public string GetFileId() { }

			public Update Set(string var1, AndroidJavaObject var2) { }

			public Update SetCommentId(string var1) { }

			public Update SetFields(string var1) { }

			public Update SetFileId(string var1) { }

			public Update SetForm(string var1) { }

			public Update SetPrettyPrint(bool var1) { }

			public Update SetQuotaId(string var1) { }

		}


		public Comments(AndroidJavaObject javaObject) { }

		public Create create(string var1, Comment var2) { }

		public Delete delete(string var1, string var2) { }

		public Get get(string var1, string var2) { }

		public List list(string var1) { }

		public Update update(string var1, string var2, Comment var3) { }

	}

	internal class DriveScopes : JavaObjectWrapper
	{
		private const string CLASS_NAME; //Field offset: 0x0
		private static readonly AndroidJavaClass sJavaClass; //Field offset: 0x0
		public static string SCOPE_DRIVE; //Field offset: 0x8
		public static string SCOPE_DRIVE_FILE; //Field offset: 0x10
		public static string SCOPE_DRIVE_READONLY; //Field offset: 0x18
		public static string SCOPE_DRIVE_METADATA; //Field offset: 0x20
		public static string SCOPE_DRIVE_METADATA_READONLY; //Field offset: 0x28
		public static string SCOPE_DRIVE_APPDATA; //Field offset: 0x30

		private static DriveScopes() { }

		public DriveScopes(AndroidJavaObject javaObject) { }

		public static HashSet<String> all() { }

	}

	internal class Files : JavaObjectWrapper
	{
		internal class Copy : DriveRequest<File>
		{

			public Copy(AndroidJavaObject javaObject) { }

			public File Execute() { }

			public Copy Set(string var1, AndroidJavaObject var2) { }

			public Copy SetFields(string var1) { }

			public Copy SetForm(string var1) { }

			public Copy SetPrettyPrint(bool var1) { }

			public Copy SetQuotaId(string var1) { }

		}

		internal class Create : DriveRequest<File>
		{

			public Create(AndroidJavaObject javaObject) { }

			public File Execute() { }

			public Create Set(string var1, AndroidJavaObject var2) { }

			public Create SetFields(string var1) { }

			public Create SetForm(string var1) { }

			public Create SetPrettyPrint(bool var1) { }

			public Create SetQuotaId(string var1) { }

		}

		internal class Delete : DriveRequest<Void>
		{

			public Delete(AndroidJavaObject javaObject) { }

			public void Execute() { }

			public Delete Set(string var1, AndroidJavaObject var2) { }

			public Delete SetFields(string var1) { }

			public Delete SetForm(string var1) { }

			public Delete SetPrettyPrint(bool var1) { }

			public Delete SetQuotaId(string var1) { }

		}

		internal class EmptyRecycle : DriveRequest<Void>
		{

			public EmptyRecycle(AndroidJavaObject javaObject) { }

			public void Execute() { }

			public EmptyRecycle Set(string var1, AndroidJavaObject var2) { }

			public EmptyRecycle SetFields(string var1) { }

			public EmptyRecycle SetForm(string var1) { }

			public EmptyRecycle SetPrettyPrint(bool var1) { }

			public EmptyRecycle SetQuotaId(string var1) { }

		}

		internal class Get : DriveRequest<File>
		{

			public Get(AndroidJavaObject javaObject) { }

			public File Execute() { }

			public AndroidJavaObject ExecuteContent() { }

			public void ExecuteContentAndDownloadTo(FileOutputStream var1) { }

			public AndroidJavaObject ExecuteContentAsInputStream() { }

			public bool GetAcknowledgeDownloadRisk() { }

			public string GetFileId() { }

			public bool IsAcknowledgeDownloadRisk() { }

			public Get Set(string var1, AndroidJavaObject var2) { }

			public Get SetAcknowledgeDownloadRisk(bool var1) { }

			public Get SetFields(string var1) { }

			public Get SetFileId(string var1) { }

			public Get SetForm(string var1) { }

			public Get SetPrettyPrint(bool var1) { }

			public Get SetQuotaId(string var1) { }

		}

		internal class List : DriveRequest<FileList>
		{

			public List(AndroidJavaObject javaObject) { }

			public FileList Execute() { }

			public string GetContainers() { }

			public string GetCursor() { }

			public string GetOrderBy() { }

			public int GetPageSize() { }

			public string GetQueryParam() { }

			public List Set(string var1, AndroidJavaObject var2) { }

			public List SetContainers(string var1) { }

			public List SetCursor(string var1) { }

			public List SetFields(string var1) { }

			public List SetForm(string var1) { }

			public List SetOrderBy(string var1) { }

			public List SetPageSize(int var1) { }

			public List SetPrettyPrint(bool var1) { }

			public List SetQueryParam(string var1) { }

			public List SetQuotaId(string var1) { }

		}

		internal class Subscribe : DriveRequest<Channel>
		{

			public Subscribe(AndroidJavaObject javaObject) { }

			public Channel Execute() { }

			public string GetFileId() { }

			public Subscribe Set(string var1, AndroidJavaObject var2) { }

			public Subscribe SetFields(string var1) { }

			public Subscribe SetFileId(string var1) { }

			public Subscribe SetForm(string var1) { }

			public Subscribe SetPrettyPrint(bool var1) { }

			public Subscribe SetQuotaId(string var1) { }

		}

		internal class Update : DriveRequest<File>
		{

			public Update(AndroidJavaObject javaObject) { }

			public File Execute() { }

			public string GetAddParentFolder() { }

			public string GetFileId() { }

			public string GetRemoveParentFolder() { }

			public Update Set(string var1, AndroidJavaObject var2) { }

			public Update SetAddParentFolder(string var1) { }

			public Update SetFields(string var1) { }

			public Update SetFileId(string var1) { }

			public Update SetForm(string var1) { }

			public Update SetPrettyPrint(bool var1) { }

			public Update SetQuotaId(string var1) { }

			public Update SetRemoveParentFolder(string var1) { }

		}


		public Files(AndroidJavaObject javaObject) { }

		public Copy copy(string var1, File var2) { }

		public Create create(File var1) { }

		public Create create(File var1, FileContent var2) { }

		public Create create(File var1, InputStreamContent var2) { }

		public Delete delete(string var1) { }

		public EmptyRecycle emptyRecycle() { }

		public Get get(string var1) { }

		public List list() { }

		public Subscribe subscribe(string var1, Channel var2) { }

		public Update update(string var1, File var2) { }

		public Update update(string var1, File var2, AndroidJavaObject var3) { }

	}

	internal class HistoryVersions : JavaObjectWrapper
	{
		internal class Delete : DriveRequest<Void>
		{

			public Delete(AndroidJavaObject javaObject) { }

			public void Execute() { }

			public Delete GetFileId() { }

			public Delete GetHistoryVersionId() { }

			public Delete Set(string var1, AndroidJavaObject var2) { }

			public Delete SetFields(string var1) { }

			public Delete SetFileId(string var1) { }

			public Delete SetForm(string var1) { }

			public Delete SetHistoryVersionId(string var1) { }

			public Delete SetPrettyPrint(bool var1) { }

			public Delete SetQuotaId(string var1) { }

		}

		internal class Get : DriveRequest<HistoryVersion>
		{

			public Get(AndroidJavaObject javaObject) { }

			public HistoryVersion Execute() { }

			public AndroidJavaObject ExecuteContent() { }

			public void ExecuteContentAndDownloadTo(AndroidJavaObject var1) { }

			public AndroidJavaObject ExecuteContentAsInputStream() { }

			public bool GetAcknowledgeDownloadRisk() { }

			public string GetFileId() { }

			public string GetHistoryVersionId() { }

			public bool IsAcknowledgeDownloadRisk() { }

			public Get Set(string var1, AndroidJavaObject var2) { }

			public Get SetAcknowledgeDownloadRisk(bool var1) { }

			public Get SetFields(string var1) { }

			public Get SetFileId(string var1) { }

			public Get SetForm(string var1) { }

			public Get SetHistoryVersionId(string var1) { }

			public Get SetPrettyPrint(bool var1) { }

			public Get SetQuotaId(string var1) { }

		}

		internal class List : DriveRequest<HistoryVersionList>
		{

			public List(AndroidJavaObject javaObject) { }

			public HistoryVersionList Execute() { }

			public string GetCursor() { }

			public string GetFileId() { }

			public int GetPageSize() { }

			public List Set(string var1, AndroidJavaObject var2) { }

			public List SetCursor(string var1) { }

			public List SetFields(string var1) { }

			public List SetFileId(string var1) { }

			public List SetForm(string var1) { }

			public List SetPageSize(int var1) { }

			public List SetPrettyPrint(bool var1) { }

			public List SetQuotaId(string var1) { }

		}

		internal class Update : DriveRequest<HistoryVersion>
		{

			public Update(AndroidJavaObject javaObject) { }

			public HistoryVersion Execute() { }

			public string GetFileId() { }

			public string GetHistoryVersionId() { }

			public Update Set(string var1, AndroidJavaObject var2) { }

			public Update SetFields(string var1) { }

			public Update SetFileId(string var1) { }

			public Update SetForm(string var1) { }

			public Update SetHistoryVersionId(string var1) { }

			public Update SetPrettyPrint(bool var1) { }

			public Update SetQuotaId(string var1) { }

		}


		public HistoryVersions(AndroidJavaObject javaObject) { }

		public Delete delete(string var1, string var2) { }

		public Get get(string var1, string var2) { }

		public List list(string var1) { }

		public Update update(string var1, string var2, HistoryVersion var3) { }

	}

	internal class Replies : JavaObjectWrapper
	{
		internal class Create : DriveRequest<Reply>
		{

			public Create(AndroidJavaObject javaObject) { }

			public Reply Execute() { }

			public string GetCommentId() { }

			public string GetFileId() { }

			public Create Set(string var1, AndroidJavaObject var2) { }

			public Create SetCommentId(string var1) { }

			public Create SetFields(string var1) { }

			public Create SetFileId(string var1) { }

			public Create SetForm(string var1) { }

			public Create SetPrettyPrint(bool var1) { }

			public Create SetQuotaId(string var1) { }

		}

		internal class Delete : DriveRequest<Void>
		{

			public Delete(AndroidJavaObject javaObject) { }

			public void Execute() { }

			public Delete GetCommentId() { }

			public Delete GetFileId() { }

			public Delete GetReplyId() { }

			public Delete Set(string var1, AndroidJavaObject var2) { }

			public Delete SetCommentId(string var1) { }

			public Delete SetFields(string var1) { }

			public Delete SetFileId(string var1) { }

			public Delete SetForm(string var1) { }

			public Delete SetPrettyPrint(bool var1) { }

			public Delete SetQuotaId(string var1) { }

			public Delete SetReplyId(string var1) { }

		}

		internal class Get : DriveRequest<Reply>
		{

			public Get(AndroidJavaObject javaObject) { }

			public Reply Execute() { }

			public string GetCommentId() { }

			public string GetFileId() { }

			public bool IsIncludeDeleted() { }

			public Get Set(string var1, AndroidJavaObject var2) { }

			public Get SetCommentId(string var1) { }

			public Get SetFields(string var1) { }

			public Get SetFileId(string var1) { }

			public Get SetForm(string var1) { }

			public Get SetIncludeDeleted(bool var1) { }

			public Get SetPrettyPrint(bool var1) { }

			public Get SetQuotaId(string var1) { }

		}

		internal class List : DriveRequest<ReplyList>
		{

			public List(AndroidJavaObject javaObject) { }

			public ReplyList Execute() { }

			public string GetCommentId() { }

			public string GetCursor() { }

			public string GetFileId() { }

			public bool GetIncludeDeleted() { }

			public int GetPageSize() { }

			public bool IsIncludeDeleted() { }

			public List Set(string var1, AndroidJavaObject var2) { }

			public List SetCommentId(int var1) { }

			public List SetCursor(string var1) { }

			public List SetFields(string var1) { }

			public List SetFileId(string var1) { }

			public List SetForm(string var1) { }

			public List SetIncludeDeleted(bool var1) { }

			public List SetPageSize(int var1) { }

			public List SetPrettyPrint(bool var1) { }

			public List SetQuotaId(string var1) { }

		}

		internal class Update : DriveRequest<Reply>
		{

			public Update(AndroidJavaObject javaObject) { }

			public Reply Execute() { }

			public string GetFileId() { }

			public string GetReplyId() { }

			public Update Set(string var1, AndroidJavaObject var2) { }

			public Update SetFields(string var1) { }

			public Update SetFileId(string var1) { }

			public Update SetForm(string var1) { }

			public Update SetPrettyPrint(bool var1) { }

			public Update SetQuotaId(string var1) { }

			public Update SetReplyId(string var1) { }

		}


		public Replies(AndroidJavaObject javaObject) { }

		public Create create(string var1, string var2, Reply var3) { }

		public Delete delete(string var1, string var2, string var3) { }

		public Get get(string var1, string var2, string var3) { }

		public List list(string var1, string var2) { }

		public Update update(string var1, string var2, string var3, Reply var4) { }

	}


	public Drive(AndroidJavaObject javaObject) { }

	public About about() { }

	public Changes changes() { }

	public Channels channels() { }

	public Comments comments() { }

	public Files files() { }

	public HistoryVersions historyVersions() { }

	public Replies replies() { }

}
