namespace PGCompany.Gui;

internal sealed class ScalerByCameraDistance : MonoBehaviour
{
	[SerializeField]
	private float minScale; //Field offset: 0x20
	[SerializeField]
	private float maxScale; //Field offset: 0x24
	[SerializeField]
	private float minDistance; //Field offset: 0x28
	[SerializeField]
	private float maxDistance; //Field offset: 0x2C
	[SerializeField]
	private bool useCurveForScaleValue; //Field offset: 0x30
	[SerializeField]
	private AnimationCurve scalerCurve; //Field offset: 0x38
	[SerializeField]
	private bool scaleByFOV; //Field offset: 0x40
	[SerializeField]
	private float defaultFOV; //Field offset: 0x44
	private float 与世东万丂丒丏东丒; //Field offset: 0x48

	public ScalerByCameraDistance() { }

	private void LateUpdate() { }

}
