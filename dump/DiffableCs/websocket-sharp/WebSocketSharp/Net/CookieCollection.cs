namespace WebSocketSharp.Net;

[DefaultMember("Item")]
public class CookieCollection : ICollection, IEnumerable
{
	private List<Cookie> _list; //Field offset: 0x10
	private object _sync; //Field offset: 0x18

	public override int Count
	{
		 get { } //Length: 60
	}

	public override bool IsSynchronized
	{
		 get { } //Length: 5
	}

	internal IEnumerable<Cookie> Sorted
	{
		internal get { } //Length: 221
	}

	public override object SyncRoot
	{
		 get { } //Length: 114
	}

	public CookieCollection() { }

	public void Add(Cookie cookie) { }

	private static int compareCookieWithinSorted(Cookie x, Cookie y) { }

	public override void CopyTo(Array array, int index) { }

	public override int get_Count() { }

	public override bool get_IsSynchronized() { }

	internal IEnumerable<Cookie> get_Sorted() { }

	public override object get_SyncRoot() { }

	public override IEnumerator GetEnumerator() { }

	internal static CookieCollection Parse(string value, bool response) { }

	private static CookieCollection parseRequest(string value) { }

	private static CookieCollection parseResponse(string value) { }

	private int searchCookie(Cookie cookie) { }

	internal void SetOrRemove(Cookie cookie) { }

	internal void SetOrRemove(CookieCollection cookies) { }

	private static String[] splitCookieHeaderValue(string value) { }

}
