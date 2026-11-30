namespace PGCompany.BattlePass;

[CreateAssetMenu(fileName = "BPCharacterPositions", menuName = "Rilisoft/SO/BPCharacterPositions")]
internal class BPCharacterPositions : ScriptableObject
{
	public class PositionDescription
	{
		[SerializeField]
		internal string ItemId; //Field offset: 0x10
		[SerializeField]
		internal Vector3 Position; //Field offset: 0x18
		[SerializeField]
		internal Vector3 Rotation; //Field offset: 0x24
		[SerializeField]
		internal Vector3 axisOfRotationOffset; //Field offset: 0x30

		public PositionDescription() { }

	}

	[CompilerGenerated]
	private sealed class 且世丗丟东不丗七丒
	{
		public string itemId; //Field offset: 0x10

		public 且世丗丟东不丗七丒() { }

		internal bool 丒不丁丟丗丞三丆下(PositionDescription s) { }

	}

	private static BPCharacterPositions _instance; //Field offset: 0x0
	[SerializeField]
	private List<PositionDescription> Storage; //Field offset: 0x18

	internal static BPCharacterPositions Instance
	{
		internal get { } //Length: 239
	}

	public BPCharacterPositions() { }

	internal static BPCharacterPositions get_Instance() { }

	internal static PositionDescription 一与丙东丛丐丞东世(string 丟东不万上不丌丆且) { }

}
