namespace BestHTTP.Logger;

public interface ILogger
{

	public string FormatErr
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string FormatEx
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string FormatInfo
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string FormatVerbose
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public string FormatWarn
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public Loglevels Level
	{
		 get { } //Length: 0
		 set { } //Length: 0
	}

	public void Error(string division, string err) { }

	public void Exception(string division, string msg, Exception ex) { }

	public string get_FormatErr() { }

	public string get_FormatEx() { }

	public string get_FormatInfo() { }

	public string get_FormatVerbose() { }

	public string get_FormatWarn() { }

	public Loglevels get_Level() { }

	public void Information(string division, string info) { }

	public void set_FormatErr(string value) { }

	public void set_FormatEx(string value) { }

	public void set_FormatInfo(string value) { }

	public void set_FormatVerbose(string value) { }

	public void set_FormatWarn(string value) { }

	public void set_Level(Loglevels value) { }

	public void Verbose(string division, string verb) { }

	public void Warning(string division, string warn) { }

}
