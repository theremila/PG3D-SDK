namespace Rilisoft;

internal class CuttedOfferItem : ISerializationCallbackReceiver, IEquatable<CuttedOfferItem>
{
	internal OfferItemType Type; //Field offset: 0x10
	internal string Id; //Field offset: 0x18
	internal int Count; //Field offset: 0x20
	[SerializeField]
	private string _serialized; //Field offset: 0x28

	internal string UniqueId
	{
		internal get { } //Length: 5
	}

	internal CuttedOfferItem() { }

	internal CuttedOfferItem(OfferItemType 专万丁丌且丌万丟丘, string 丟丝万丏丟丑丈丗业, int 且丌丑丟丟一世不丙 = 1) { }

	public virtual bool Equals(object 且丄丐丄丒丌东丙万) { }

	public override bool Equals(CuttedOfferItem 东丙丘丘万七且专丗) { }

	internal string get_UniqueId() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	public virtual string ToString() { }

	internal static CuttedOfferItem 世丄丅丄七三不丅且(string 丛丁且不丏丑七丛丁) { }

}
