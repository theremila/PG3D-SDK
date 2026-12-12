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

	internal CuttedOfferItem(OfferItemType 丐丄丈业丆七丆不丕, string 三丄丛丛丌丂三丂丏, int 丗丟世下不不丂丄丁 = 1) { }

	public virtual bool Equals(object 丕世上丌丆丌丑丆且) { }

	public override bool Equals(CuttedOfferItem 丙丁不下下丅东丄三) { }

	internal string get_UniqueId() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	public virtual string ToString() { }

	internal static CuttedOfferItem 丌不七丈丞丐丈丞三(string 丁丅七专东上丗丁与) { }

}
