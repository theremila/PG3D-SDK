namespace WebSocketSharp;

public class CloseEventArgs : EventArgs
{
	private bool _clean; //Field offset: 0x10
	private ushort _code; //Field offset: 0x12
	private PayloadData _payloadData; //Field offset: 0x18
	private string _reason; //Field offset: 0x20

	public ushort Code
	{
		 get { } //Length: 7
	}

	internal PayloadData PayloadData
	{
		internal get { } //Length: 512
	}

	public string Reason
	{
		 get { } //Length: 27
	}

	public internal bool WasClean
	{
		 get { } //Length: 7
		internal set { } //Length: 4
	}

	internal CloseEventArgs() { }

	internal CloseEventArgs(ushort code) { }

	internal CloseEventArgs(CloseStatusCode code) { }

	internal CloseEventArgs(PayloadData payloadData) { }

	internal CloseEventArgs(ushort code, string reason) { }

	internal CloseEventArgs(CloseStatusCode code, string reason) { }

	public ushort get_Code() { }

	internal PayloadData get_PayloadData() { }

	public string get_Reason() { }

	public bool get_WasClean() { }

	internal void set_WasClean(bool value) { }

}
