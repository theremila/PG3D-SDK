namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(2)]
public class Entitlement
{
	[CompilerGenerated]
	private readonly Product <Product>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Order <Order>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly EntitlementStatus <Status>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly string <ErrorMessage>k__BackingField; //Field offset: 0x28

	internal Order Order
	{
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	internal Entitlement(Product product, Order order, EntitlementStatus status, string message = null) { }

	[CompilerGenerated]
	internal void set_Order(Order value) { }

}
