namespace BestHTTP.Forms;

public sealed class UnityForm : HTTPFormBase
{
	[CompilerGenerated]
	private WWWForm <Form>k__BackingField; //Field offset: 0x20

	public WWWForm Form
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public UnityForm() { }

	public UnityForm(WWWForm form) { }

	public virtual void CopyFrom(HTTPFormBase fields) { }

	[CompilerGenerated]
	public WWWForm get_Form() { }

	public virtual Byte[] GetData() { }

	public virtual void PrepareRequest(HTTPRequest request) { }

	[CompilerGenerated]
	public void set_Form(WWWForm value) { }

}
