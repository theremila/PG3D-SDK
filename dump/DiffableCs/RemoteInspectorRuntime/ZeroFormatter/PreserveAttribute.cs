namespace ZeroFormatter;

internal sealed class PreserveAttribute : Attribute
{
	public bool AllMembers; //Field offset: 0x10
	public bool Conditional; //Field offset: 0x11

	public PreserveAttribute() { }

}
