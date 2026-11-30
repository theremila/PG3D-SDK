namespace System.Configuration;

public class SettingsLoadedEventArgs : EventArgs
{

	public SettingsProvider Provider
	{
		 get { } //Length: 44
	}

	public SettingsLoadedEventArgs(SettingsProvider provider) { }

	public SettingsProvider get_Provider() { }

}
