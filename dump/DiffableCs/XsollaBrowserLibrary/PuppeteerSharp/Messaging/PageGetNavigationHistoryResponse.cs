namespace PuppeteerSharp.Messaging;

internal class PageGetNavigationHistoryResponse
{
	public class HistoryEntry
	{
		[CompilerGenerated]
		private int <Id>k__BackingField; //Field offset: 0x10

		public int Id
		{
			[CompilerGenerated]
			 get { } //Length: 4
		}

		[CompilerGenerated]
		public int get_Id() { }

	}

	[CompilerGenerated]
	private int <CurrentIndex>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private List<HistoryEntry> <Entries>k__BackingField; //Field offset: 0x18

	public int CurrentIndex
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public List<HistoryEntry> Entries
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[CompilerGenerated]
	public int get_CurrentIndex() { }

	[CompilerGenerated]
	public List<HistoryEntry> get_Entries() { }

}
