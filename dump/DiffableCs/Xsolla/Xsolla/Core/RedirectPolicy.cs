namespace Xsolla.Core;

public class RedirectPolicy
{
	public string return_url; //Field offset: 0x10
	public string redirect_conditions; //Field offset: 0x18
	public int delay; //Field offset: 0x20
	public string status_for_manual_redirection; //Field offset: 0x28
	public string redirect_button_caption; //Field offset: 0x30

	public RedirectPolicy() { }

}
