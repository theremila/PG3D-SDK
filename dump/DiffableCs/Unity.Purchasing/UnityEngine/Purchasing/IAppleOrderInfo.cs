namespace UnityEngine.Purchasing;

[NullableContext(2)]
public interface IAppleOrderInfo
{

	public Nullable<Guid> AppAccountToken
	{
		 get { } //Length: 0
	}

	public string AppReceipt
	{
		 get { } //Length: 0
	}

	public string jwsRepresentation
	{
		 get { } //Length: 0
	}

	public string OriginalTransactionID
	{
		 get { } //Length: 0
	}

	public OwnershipType OwnershipType
	{
		 get { } //Length: 0
	}

	[Nullable(1)]
	public string StoreName
	{
		[NullableContext(1)]
		 get { } //Length: 0
	}

	public Nullable<Guid> get_AppAccountToken() { }

	public string get_AppReceipt() { }

	public string get_jwsRepresentation() { }

	public string get_OriginalTransactionID() { }

	public OwnershipType get_OwnershipType() { }

	[NullableContext(1)]
	public string get_StoreName() { }

}
