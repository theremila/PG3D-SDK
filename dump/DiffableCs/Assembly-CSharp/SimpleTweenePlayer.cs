//Type is in global namespace

public class SimpleTweenePlayer : MonoBehaviour
{
	public bool playOnEnable; //Field offset: 0x20
	public bool initialOnDisable; //Field offset: 0x21
	public float duration; //Field offset: 0x24
	public List<SimpleTween> tweeners; //Field offset: 0x28

	public SimpleTweenePlayer() { }

	public void CollectTweeners() { }

	public void GetIniotial() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void Play() { }

	public void PlayRewers() { }

	public void SetFinal() { }

	public void SetInitial() { }

	public void Stop() { }

}
