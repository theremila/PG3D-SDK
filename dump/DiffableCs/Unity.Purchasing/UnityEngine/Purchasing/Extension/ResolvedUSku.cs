namespace UnityEngine.Purchasing.Extension;

[Nullable(0)]
[NullableContext(1)]
internal class ResolvedUSku : IEquatable<ResolvedUSku>
{
	[CompilerGenerated]
	private readonly string <USku>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ProductType <Type>k__BackingField; //Field offset: 0x18

	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		 get { } //Length: 77
	}

	internal ProductType Type
	{
		[CompilerGenerated]
		internal get { } //Length: 4
	}

	internal string USku
	{
		[CompilerGenerated]
		internal get { } //Length: 5
	}

	internal ResolvedUSku(string uSku, ProductType type) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public virtual bool Equals(object obj) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public override bool Equals(ResolvedUSku other) { }

	[CompilerGenerated]
	protected override Type get_EqualityContract() { }

	[CompilerGenerated]
	internal ProductType get_Type() { }

	[CompilerGenerated]
	internal string get_USku() { }

	[CompilerGenerated]
	public virtual int GetHashCode() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Equality(ResolvedUSku left, ResolvedUSku right) { }

	[CompilerGenerated]
	[NullableContext(2)]
	public static bool op_Inequality(ResolvedUSku left, ResolvedUSku right) { }

	[CompilerGenerated]
	protected override bool PrintMembers(StringBuilder builder) { }

	[CompilerGenerated]
	public virtual string ToString() { }

}
