namespace PuppeteerSharp.Messaging;

internal class LogEntryAddedResponse
{
	public class LogEntry
	{
		[CompilerGenerated]
		private TargetType <Source>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private RemoteObject[] <Args>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private ConsoleType <Level>k__BackingField; //Field offset: 0x20
		[CompilerGenerated]
		private string <Text>k__BackingField; //Field offset: 0x28
		[CompilerGenerated]
		private string <URL>k__BackingField; //Field offset: 0x30
		[CompilerGenerated]
		private Nullable<Int32> <LineNumber>k__BackingField; //Field offset: 0x38

		public RemoteObject[] Args
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public ConsoleType Level
		{
			[CompilerGenerated]
			 get { } //Length: 4
		}

		public Nullable<Int32> LineNumber
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public TargetType Source
		{
			[CompilerGenerated]
			 get { } //Length: 4
		}

		public string Text
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public string URL
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		[CompilerGenerated]
		public RemoteObject[] get_Args() { }

		[CompilerGenerated]
		public ConsoleType get_Level() { }

		[CompilerGenerated]
		public Nullable<Int32> get_LineNumber() { }

		[CompilerGenerated]
		public TargetType get_Source() { }

		[CompilerGenerated]
		public string get_Text() { }

		[CompilerGenerated]
		public string get_URL() { }

	}

	[CompilerGenerated]
	private LogEntry <Entry>k__BackingField; //Field offset: 0x10

	public LogEntry Entry
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[CompilerGenerated]
	public LogEntry get_Entry() { }

}
