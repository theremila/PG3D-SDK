namespace UsingTheirs.RemoteInspector;

[ZeroFormattable]
public class RemoteScene
{
	[CompilerGenerated]
	private string <path>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <isActive>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private RemoteGameObject[] <rootGameObjects>k__BackingField; //Field offset: 0x20

	[Index(1)]
	public override bool isActive
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[Index(0)]
	public override string path
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[Index(2)]
	public override RemoteGameObject[] rootGameObjects
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public RemoteScene() { }

	[CompilerGenerated]
	public override bool get_isActive() { }

	[CompilerGenerated]
	public override string get_path() { }

	[CompilerGenerated]
	public override RemoteGameObject[] get_rootGameObjects() { }

	[CompilerGenerated]
	public override void set_isActive(bool value) { }

	[CompilerGenerated]
	public override void set_path(string value) { }

	[CompilerGenerated]
	public override void set_rootGameObjects(RemoteGameObject[] value) { }

}
