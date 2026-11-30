//Type is in global namespace

public class ScenMapBounds : ScriptableObject
{
	public Bounds bounds; //Field offset: 0x18
	public float miniMapZoom; //Field offset: 0x30
	public float worldMapZoom; //Field offset: 0x34
	public float miniMapTextMultiplier; //Field offset: 0x38

	public ScenMapBounds() { }

}
