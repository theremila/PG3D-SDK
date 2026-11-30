namespace WebSocketSharp.Net;

public class NetworkCredential
{
	private string _domain; //Field offset: 0x10
	private string _password; //Field offset: 0x18
	private string _userName; //Field offset: 0x20

	public string Domain
	{
		 get { } //Length: 27
	}

	public string Password
	{
		 get { } //Length: 27
	}

	public string UserName
	{
		 get { } //Length: 7
	}

	public string get_Domain() { }

	public string get_Password() { }

	public string get_UserName() { }

}
