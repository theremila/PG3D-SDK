namespace Rilisoft;

internal sealed class FortItemStatesContainer : ISerializationCallbackReceiver
{
	[SerializeField]
	private List<FortItemState> _states; //Field offset: 0x10
	internal Dictionary<String, FortItemState> States; //Field offset: 0x18

	public FortItemStatesContainer() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}
