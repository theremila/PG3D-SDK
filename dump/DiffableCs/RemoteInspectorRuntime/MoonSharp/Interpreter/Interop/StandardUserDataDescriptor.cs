namespace MoonSharp.Interpreter.Interop;

internal class StandardUserDataDescriptor : DispatchingUserDataDescriptor, IWireableDescriptor
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<MoonSharpHideMemberAttribute, String> <>9__5_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal string <FillMemberList>b__5_0(MoonSharpHideMemberAttribute a) { }

	}

	[CompilerGenerated]
	private InteropAccessMode <AccessMode>k__BackingField; //Field offset: 0x40

	public private InteropAccessMode AccessMode
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public StandardUserDataDescriptor(Type type, InteropAccessMode accessMode, string friendlyName = null) { }

	private void FillMemberList() { }

	[CompilerGenerated]
	public InteropAccessMode get_AccessMode() { }

	public override void PrepareForWiring(Table t) { }

	private void Serialize(Table t, IEnumerable<KeyValuePair`2<String, IMemberDescriptor>> members) { }

	[CompilerGenerated]
	private void set_AccessMode(InteropAccessMode value) { }

}
