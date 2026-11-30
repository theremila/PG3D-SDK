//Type is in global namespace

[Obfuscation(Exclude = True)]
public class AGSWhispersyncClient : MonoBehaviour
{
	[CompilerGenerated]
	private static Action OnNewCloudDataEvent; //Field offset: 0x0
	[CompilerGenerated]
	private static Action OnDataUploadedToCloudEvent; //Field offset: 0x8
	[CompilerGenerated]
	private static Action OnThrottledEvent; //Field offset: 0x10
	[CompilerGenerated]
	private static Action OnDiskWriteCompleteEvent; //Field offset: 0x18
	[CompilerGenerated]
	private static Action OnFirstSynchronizeEvent; //Field offset: 0x20
	[CompilerGenerated]
	private static Action OnAlreadySynchronizedEvent; //Field offset: 0x28
	[CompilerGenerated]
	private static Action OnSyncFailedEvent; //Field offset: 0x30
	public static string failReason; //Field offset: 0x38

	public static event Action OnAlreadySynchronizedEvent
	{
		[CompilerGenerated]
		 add { } //Length: 242
		[CompilerGenerated]
		 remove { } //Length: 242
	}

	public static event Action OnDataUploadedToCloudEvent
	{
		[CompilerGenerated]
		 add { } //Length: 242
		[CompilerGenerated]
		 remove { } //Length: 242
	}

	public static event Action OnDiskWriteCompleteEvent
	{
		[CompilerGenerated]
		 add { } //Length: 242
		[CompilerGenerated]
		 remove { } //Length: 242
	}

	public static event Action OnFirstSynchronizeEvent
	{
		[CompilerGenerated]
		 add { } //Length: 242
		[CompilerGenerated]
		 remove { } //Length: 242
	}

	public static event Action OnNewCloudDataEvent
	{
		[CompilerGenerated]
		 add { } //Length: 238
		[CompilerGenerated]
		 remove { } //Length: 238
	}

	public static event Action OnSyncFailedEvent
	{
		[CompilerGenerated]
		 add { } //Length: 242
		[CompilerGenerated]
		 remove { } //Length: 242
	}

	public static event Action OnThrottledEvent
	{
		[CompilerGenerated]
		 add { } //Length: 242
		[CompilerGenerated]
		 remove { } //Length: 242
	}

	private static AGSWhispersyncClient() { }

	public AGSWhispersyncClient() { }

	[CompilerGenerated]
	public static void add_OnAlreadySynchronizedEvent(Action value) { }

	[CompilerGenerated]
	public static void add_OnDataUploadedToCloudEvent(Action value) { }

	[CompilerGenerated]
	public static void add_OnDiskWriteCompleteEvent(Action value) { }

	[CompilerGenerated]
	public static void add_OnFirstSynchronizeEvent(Action value) { }

	[CompilerGenerated]
	public static void add_OnNewCloudDataEvent(Action value) { }

	[CompilerGenerated]
	public static void add_OnSyncFailedEvent(Action value) { }

	[CompilerGenerated]
	public static void add_OnThrottledEvent(Action value) { }

	public static void Flush() { }

	public static AGSGameDataMap GetGameData() { }

	public static void OnAlreadySynchronized() { }

	public static void OnDataUploadedToCloud() { }

	public static void OnDiskWriteComplete() { }

	public static void OnFirstSynchronize() { }

	public static void OnNewCloudData() { }

	public static void OnSyncFailed(string failReason) { }

	public static void OnThrottled() { }

	[CompilerGenerated]
	public static void remove_OnAlreadySynchronizedEvent(Action value) { }

	[CompilerGenerated]
	public static void remove_OnDataUploadedToCloudEvent(Action value) { }

	[CompilerGenerated]
	public static void remove_OnDiskWriteCompleteEvent(Action value) { }

	[CompilerGenerated]
	public static void remove_OnFirstSynchronizeEvent(Action value) { }

	[CompilerGenerated]
	public static void remove_OnNewCloudDataEvent(Action value) { }

	[CompilerGenerated]
	public static void remove_OnSyncFailedEvent(Action value) { }

	[CompilerGenerated]
	public static void remove_OnThrottledEvent(Action value) { }

	public static void Synchronize() { }

}
