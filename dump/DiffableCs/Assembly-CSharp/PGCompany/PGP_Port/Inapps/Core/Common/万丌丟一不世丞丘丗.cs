namespace PGCompany.PGP_Port.Inapps.Core.Common;

public abstract class 万丌丟一不世丞丘丗 : Store, 丂上东丞上丑下且不
{
	[CompilerGenerated]
	private sealed class 丆丁丑丈且丛且三专
	{
		public string transactionId; //Field offset: 0x10

		public 丆丁丑丈且丛且三专() { }

		internal bool 丂丄不一丂丂上丞丑(ProductDescription x) { }

	}

	[CompilerGenerated]
	private sealed class 丒丁上丕下丘丕丅七
	{
		public ProductDescription product; //Field offset: 0x10

		public 丒丁上丕下丘丕丅七() { }

		internal bool 丗丅丏丛丈与丙丆丌(ProductDescription x) { }

	}

	private readonly Dictionary<String, ICart> 三且丞丐一不业丌丂; //Field offset: 0x58
	private readonly List<ProductDescription> 丛三七世不丐下东且; //Field offset: 0x60
	[CompilerGenerated]
	private ConnectionState <丁下丝上丕不丞上东>k__BackingField; //Field offset: 0x68

	protected 丂上东丞上丑下且不 丌丈丙丕与丐东业丝
	{
		 get { } //Length: 4
	}

	internal abstract string 丒与丅东上且丌丗世
	{
		internal get { } //Length: 0
	}

	internal ConnectionState 且与且且东丂不东丌
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	protected 万丌丟一不世丞丘丗() { }

	public virtual void CheckEntitlement(ProductDefinition 七世世丒丅七丕丑下) { }

	public virtual void Connect() { }

	public virtual void FetchProducts(IReadOnlyCollection<ProductDefinition> 丐丑世丆丌丘且专丌) { }

	public virtual void FetchPurchases() { }

	public virtual void FinishTransaction(PendingOrder 且丙丝丁万丞丛业丒) { }

	public virtual void Purchase(ICart 丑丂丞且不丑上不丗) { }

	protected 丂上东丞上丑下且不 丂丑东下丘丌专丒丞() { }

	private override void 与丒丄丝丝丆丄业丛(丕丏专丛丙丅下业丐 一七一丏业万丟丙丄) { }

	protected abstract void 丏不丗丏丟丟丁东丅(ProductDefinition 七世世丒丅七丕丑下, string 丆万丘业丕专丈上丅) { }

	internal abstract string 丏业且丒上丙丗丏丆() { }

	[CompilerGenerated]
	internal ConnectionState 专丘业丗丛丐丗丈万() { }

	private override void 且丌丐丈世丏丞东丏(string 七丗不下丒七七业丐) { }

	protected abstract void 丕丅丒丅丐丗与下丛(ProductDefinition 七世世丒丅七丕丑下, string 丁且业丕丞丌丌丅丛) { }

	[CompilerGenerated]
	private void 业上三丐东丒且与丙(ConnectionState 丞丟丟上七丗不下丐) { }

	private override void 丝与且丄丛丅丅丁丛(string 丟业上丕丛丗且丘丙, string 丝丁丑下丈丛与丁丞, string 丁且业丕丞丌丌丅丛) { }

	private override void 丞七东丞且丗丙万万(List<ProductDescription> 丐丑世丆丌丘且专丌) { }

	private ICart 丞上七不丕三丘丑七(string 丟业上丕丛丗且丘丙) { }

	protected abstract void 丞丐丗丘丞丟上世丞(ReadOnlyCollection<ProductDefinition> 丐丑世丆丌丘且专丌) { }

	private ICart 丟丗丝世丒丗丙丄丄(string 丟业上丕丛丗且丘丙) { }

}
