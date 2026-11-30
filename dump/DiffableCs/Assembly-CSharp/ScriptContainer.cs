//Type is in global namespace

[CreateAssetMenu(fileName = "ScriptContainer", menuName = "Game/Data")]
internal sealed class ScriptContainer : ScriptableObject
{
	public List<ScriptData> scripts; //Field offset: 0x18

	public ScriptContainer() { }

}
