namespace Firebase.Messaging;

internal class FirebaseMessageInternal : IDisposable
{
	private HandleRef swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x20

	public string collapse_key
	{
		 get { } //Length: 321
	}

	public IDictionary<String, String> data
	{
		 get { } //Length: 348
	}

	public string error
	{
		 get { } //Length: 321
	}

	public string error_description
	{
		 get { } //Length: 321
	}

	public string from
	{
		 get { } //Length: 321
	}

	public string link
	{
		 get { } //Length: 321
	}

	public string message_id
	{
		 get { } //Length: 321
	}

	public string message_type
	{
		 get { } //Length: 321
	}

	internal FirebaseNotificationInternal notification
	{
		internal get { } //Length: 392
	}

	public bool notification_opened
	{
		 get { } //Length: 295
	}

	public string priority
	{
		 get { } //Length: 321
	}

	public CharVector raw_data
	{
		 get { } //Length: 348
	}

	public int time_to_live
	{
		 get { } //Length: 291
	}

	public string to
	{
		 get { } //Length: 321
	}

	internal FirebaseMessageInternal(IntPtr cPtr, bool cMemoryOwn) { }

	public override void Dispose() { }

	public override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public string get_collapse_key() { }

	public IDictionary<String, String> get_data() { }

	public string get_error() { }

	public string get_error_description() { }

	public string get_from() { }

	public string get_link() { }

	public string get_message_id() { }

	public string get_message_type() { }

	internal FirebaseNotificationInternal get_notification() { }

	public bool get_notification_opened() { }

	public string get_priority() { }

	public CharVector get_raw_data() { }

	public int get_time_to_live() { }

	public string get_to() { }

}
