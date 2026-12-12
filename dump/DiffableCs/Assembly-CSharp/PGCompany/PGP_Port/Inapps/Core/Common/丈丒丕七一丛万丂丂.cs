namespace PGCompany.PGP_Port.Inapps.Core.Common;

public abstract class 丈丒丕七一丛万丂丂 : Store, 丙万丕丑东丄丕不丏
{
	[CompilerGenerated]
	private sealed class 七东东上下下不丏万
	{
		public string transactionId; //Field offset: 0x10

		public 七东东上下下不丏万() { }

		internal bool 三丒丕丛丛一万丏丕(ProductDescription x) { }

	}

	[CompilerGenerated]
	private sealed class 丟丈丐七丈丁丈丛丅
	{
		public ProductDescription product; //Field offset: 0x10

		public 丟丈丐七丈丁丈丛丅() { }

		internal bool 丗丐丄丐丏丂下丞丘(ProductDescription x) { }

	}

	private readonly Dictionary<String, ICart> 万万丈丅丝且世不与; //Field offset: 0x58
	private readonly List<ProductDescription> 与万不丒一世七丁专; //Field offset: 0x60
	[CompilerGenerated]
	private ConnectionState <业七下丗丕世丙丙丙>k__BackingField; //Field offset: 0x68

	internal ConnectionState 专丆下丕丆丈丈丏世
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	protected 丙万丕丑东丄丕不丏 且丂与三七丕丗丟丘
	{
		 get { } //Length: 4
	}

	internal abstract string 丙七丟万七丛东丈丌
	{
		internal get { } //Length: 0
	}

	protected 丈丒丕七一丛万丂丂() { }

	public virtual void CheckEntitlement(ProductDefinition 丞丄丝丟丙丕丙丟丈) { }

	public virtual void Connect() { }

	public virtual void FetchProducts(IReadOnlyCollection<ProductDefinition> 丕丒丝丞下丝丅专三) { }

	public virtual void FetchPurchases() { }

	public virtual void FinishTransaction(PendingOrder 下丆专丅不丕丈下丝) { }

	public virtual void Purchase(ICart 专上与丌丈丅丄丏东) { }

	private override void 丄万丛一丑不万丄与(string 丝一丆丁不与丄不丕, string 丑丞丝三丅丞七一丕, string 丙丗与与且丈且一与) { }

	protected abstract void 丅专业且业下上丟丞(ProductDefinition 丞丄丝丟丙丕丙丟丈, string 丒三与丛丘丂丛七丙) { }

	private override void 丆丗丅丟丐三丑丘丅(List<ProductDescription> 丕丒丝丞下丝丅专三) { }

	[CompilerGenerated]
	private void 万丐丄丆一丑丈丛丆(ConnectionState 丞丟丙丅下万丒丙七) { }

	protected 丙万丕丑东丄丕不丏 三丆上七丐丝丈丛丘() { }

	private ICart 三东丅丞一丐丂且七(string 丝一丆丁不与丄不丕) { }

	internal abstract string 下丒丁丄丕东一且丒() { }

	[CompilerGenerated]
	internal ConnectionState 下丞业丒丅万丗丑丄() { }

	protected abstract void 不丈丞下上丙丛丝丘(ProductDefinition 丞丄丝丟丙丕丙丟丈, string 丙丗与与且丈且一与) { }

	private ICart 丏一丗丛七丝一丆丈(string 丝一丆丁不与丄不丕) { }

	private override void 丒东丝丗上七丞丟与(string 丟东东丟丗丛丝世丐) { }

	protected abstract void 且且丄业丏专丅三不(ReadOnlyCollection<ProductDefinition> 丕丒丝丞下丝丅专三) { }

	private override void 丕世丛专与万丅丁丌(丑丕丛丁丙七丞万丘 三专丕万一上丗下丞) { }

}
