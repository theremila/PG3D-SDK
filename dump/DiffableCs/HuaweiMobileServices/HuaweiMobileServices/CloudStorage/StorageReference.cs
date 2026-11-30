namespace HuaweiMobileServices.CloudStorage;

public class StorageReference : JavaObjectWrapper
{

	public StorageReference(AndroidJavaObject javaObject) { }

	public StorageReference Child(string objectPath) { }

	public int CompareTo(StorageReference other) { }

	public ITask<Void> Delete() { }

	public bool Equals(object other) { }

	public IList<DownloadTask> GetActiveDownloadTasks() { }

	public IList<UploadTask> GetActiveUploadTasks() { }

	public string GetBucket() { }

	public ITask<Byte[]> GetBytes(long maxDownloadBytes) { }

	public ITask<Uri> getDownloadUrl() { }

	public DownloadTask GetFile(File destFile) { }

	public DownloadTask GetFile(string destUri) { }

	public ITask<FileMetadata> GetFileMetadata() { }

	public string GetName() { }

	public StorageReference GetParent() { }

	public string GetPath() { }

	public StorageReference GetRoot() { }

	public AGCStorageManagement GetStorage() { }

	public StreamDownloadTask GetStream(StreamHandler streamHandler) { }

	public StreamDownloadTask GetStream() { }

	public int HashCode() { }

	public ITask<ListResult> List(int max) { }

	public ITask<ListResult> List(int max, string marker) { }

	public ITask<ListResult> ListAll() { }

	public UploadTask PutBytes(Byte[] bytes, FileMetadata attribute) { }

	public UploadTask PutBytes(Byte[] bytes, FileMetadata attribute, long offset) { }

	public UploadTask PutFile(File srcFile) { }

	public UploadTask PutFile(File srcFile, FileMetadata attribute, long offset) { }

	public UploadTask PutFile(File srcFile, FileMetadata attribute) { }

	public virtual string ToString() { }

	public ITask<FileMetadata> UpdateFileMetadata(FileMetadata attribute) { }

}
