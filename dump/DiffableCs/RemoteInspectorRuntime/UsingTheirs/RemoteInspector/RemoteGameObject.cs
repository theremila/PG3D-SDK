namespace UsingTheirs.RemoteInspector;

[ZeroFormattable]
public class RemoteGameObject
{
	[CompilerGenerated]
	private string <name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private int <instanceId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <active>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private RemoteComponent[] <components>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private int <parentInstanceId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private int <pendingChildCount>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private List<RemoteGameObject> <childGameObjects>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private RemoteGameObject <parent>k__BackingField; //Field offset: 0x38

	[Index(2)]
	public override bool active
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[Index(6)]
	public override List<RemoteGameObject> childGameObjects
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[Index(3)]
	public override RemoteComponent[] components
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[Index(1)]
	public override int instanceId
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[Index(0)]
	public override string name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[IgnoreFormat]
	public override RemoteGameObject parent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[Index(4)]
	public override int parentInstanceId
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	[Index(5)]
	public override int pendingChildCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public RemoteGameObject() { }

	[CompilerGenerated]
	public override bool get_active() { }

	[CompilerGenerated]
	public override List<RemoteGameObject> get_childGameObjects() { }

	[CompilerGenerated]
	public override RemoteComponent[] get_components() { }

	[CompilerGenerated]
	public override int get_instanceId() { }

	[CompilerGenerated]
	public override string get_name() { }

	[CompilerGenerated]
	public override RemoteGameObject get_parent() { }

	[CompilerGenerated]
	public override int get_parentInstanceId() { }

	[CompilerGenerated]
	public override int get_pendingChildCount() { }

	[CompilerGenerated]
	public override void set_active(bool value) { }

	[CompilerGenerated]
	public override void set_childGameObjects(List<RemoteGameObject> value) { }

	[CompilerGenerated]
	public override void set_components(RemoteComponent[] value) { }

	[CompilerGenerated]
	public override void set_instanceId(int value) { }

	[CompilerGenerated]
	public override void set_name(string value) { }

	[CompilerGenerated]
	public override void set_parent(RemoteGameObject value) { }

	[CompilerGenerated]
	public override void set_parentInstanceId(int value) { }

	[CompilerGenerated]
	public override void set_pendingChildCount(int value) { }

}
