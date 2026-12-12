//Type is in global namespace

public class HitBox : MonoBehaviour
{
	internal enum 三丞上东丌丌丁三丘 : int
	{
		None = 0,
		Body = 1,
		Head = 2,
		Arm = 3,
		Leg = 4,
	}

	[SerializeField]
	internal 三丞上东丌丌丁三丘 bodyPart; //Field offset: 0x20
	[SerializeField]
	internal MonoBehaviour owner; //Field offset: 0x28
	[SerializeField]
	private bool isTargetingCollider; //Field offset: 0x30
	[CompilerGenerated]
	private 世一世丝三丅丗东丏 <三丘上丛一且丝丈丙>k__BackingField; //Field offset: 0x38

	internal 世一世丝三丅丗东丏 丙丂丕丏三丏三世丄
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public HitBox() { }

	private void Awake() { }

	private void OnDestroy() { }

	internal static 三丞上东丌丌丁三丘 丄丗丐丘丏下下丈世(Collider 丙丅丝一一丈丝上下) { }

	[CompilerGenerated]
	private void 丄世丁东专世三丌丞(世一世丝三丅丗东丏 丞丟丙丅下万丒丙七) { }

	internal static 世一世丝三丅丗东丏 丐七丁丕丛丞丙丁丞(Collider 丙丅丝一一丈丝上下) { }

	[CompilerGenerated]
	internal 世一世丝三丅丗东丏 业丞丆丘丟丆上丏丅() { }

}
