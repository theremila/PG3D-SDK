//Type is in global namespace

[AddComponentMenu("NJG MiniMap/NGUI/Interaction/Label FPS Counter")]
[RequireComponent(typeof(UILabel))]
public class UILabelFPSCounter : MonoBehaviour
{
	public float updateInterval; //Field offset: 0x20
	private UILabel 丏丂与下一丏上丑丒; //Field offset: 0x28
	private float 丘上丌丄一上丐与上; //Field offset: 0x30
	private float 丂丐丌专丟丌上上专; //Field offset: 0x34
	private float 丒一东一丙不三丈东; //Field offset: 0x38
	private float 东丞一丘丟与丙丟七; //Field offset: 0x3C
	private double 丗丅上丘丆且丘专七; //Field offset: 0x40
	private float 丙丌与丈三丞丆一丑; //Field offset: 0x48

	public UILabelFPSCounter() { }

	public float GetFPS() { }

	public bool HasFPS() { }

	private void Start() { }

	private void Update() { }

}
