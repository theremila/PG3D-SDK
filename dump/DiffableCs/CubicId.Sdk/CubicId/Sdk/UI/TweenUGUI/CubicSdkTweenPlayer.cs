namespace CubicId.Sdk.UI.TweenUGUI;

public sealed class CubicSdkTweenPlayer : MonoBehaviour
{
	public bool playOnEnable; //Field offset: 0x20
	public bool initialOnDisable; //Field offset: 0x21
	public float duration; //Field offset: 0x24
	public List<CubicSdkTween> tweens; //Field offset: 0x28

	public CubicSdkTweenPlayer() { }

	public void CollectTweens() { }

	public void GetIniotial() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void Play() { }

	public void PlayReverse() { }

	public void SetFinal() { }

	public void SetInitial() { }

	public void Stop() { }

}
