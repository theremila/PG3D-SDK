namespace UnityEngine;

[Obsolete("Use UnityWebRequest, a fully featured replacement which is more efficient and has additional features")]
public class WWW : CustomYieldInstruction, IDisposable
{
	private UnityWebRequest _uwr; //Field offset: 0x10

	public Byte[] bytes
	{
		 get { } //Length: 327
	}

	public string error
	{
		 get { } //Length: 261
	}

	public bool isDone
	{
		 get { } //Length: 29
	}

	public virtual bool keepWaiting
	{
		 get { } //Length: 36
	}

	public string url
	{
		 get { } //Length: 29
	}

	public WWW(string url) { }

	public override void Dispose() { }

	public Byte[] get_bytes() { }

	public string get_error() { }

	public bool get_isDone() { }

	public virtual bool get_keepWaiting() { }

	public string get_url() { }

	public static string UnEscapeURL(string s) { }

	public static string UnEscapeURL(string s, Encoding e) { }

	private bool WaitUntilDoneIfPossible() { }

}
