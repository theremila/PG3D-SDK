namespace System.IO.Compression;

public static class ZipFile
{

	public static void ExtractToDirectory(string sourceArchiveFileName, string destinationDirectoryName) { }

	public static void ExtractToDirectory(string sourceArchiveFileName, string destinationDirectoryName, Encoding entryNameEncoding) { }

	public static void ExtractToDirectory(string sourceArchiveFileName, string destinationDirectoryName, Encoding entryNameEncoding, bool overwrite) { }

	public static ZipArchive Open(string archiveFileName, ZipArchiveMode mode, Encoding entryNameEncoding) { }

}
