//Type is in global namespace

internal sealed class GeneratorIndications : PGBehaviour
{
	private class GeneratorPoints
	{
		public string point; //Field offset: 0x10
		public WorldPosIndicatonItem_Filling indicator; //Field offset: 0x18
		public FortDamageableGenerator currentActivateGenerate; //Field offset: 0x20
		public List<FortDamageableGenerator> listGenerators; //Field offset: 0x28

		public GeneratorPoints() { }

	}

	private class 三三七专丐世丒丙丆
	{
		public DamageableObject 丏专专丏丌丒丑丗业; //Field offset: 0x10
		public WorldPosIndicatonItem_Filling 丈丗丞一丐丆下丅世; //Field offset: 0x18
		public string 丈业与且与三丅丐丝; //Field offset: 0x20
		public string 丄丐业下不万业丏丈; //Field offset: 0x28
		public float 丅丗丗丝与万一且三; //Field offset: 0x30
		public bool 丞丐丆丟上丂不万丘; //Field offset: 0x34
		public bool 丏丈世丁世万丈丑丂; //Field offset: 0x35
		public float 三丏不世不业且与丐; //Field offset: 0x38

		public 三三七专丐世丒丙丆() { }

	}

	private Color 丄七丗丑丞丒丑丂丅; //Field offset: 0x50
	private Color 下三东上丆三丘丟丈; //Field offset: 0x60
	[SerializeField]
	private List<GeneratorPoints> _listGeneratorPoints; //Field offset: 0x70
	private bool 丆丗东丞七一且丐七; //Field offset: 0x78
	private List<三三七专丐世丒丙丆> 专东丈丘世业丌丟丞; //Field offset: 0x80
	[SerializeField]
	private float deleyTimeChangeColor; //Field offset: 0x88
	[SerializeField]
	private float timeToHidePoint; //Field offset: 0x8C

	public GeneratorIndications() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void Update() { }

	private void 丄丏丒业丄丁东丌万() { }

	private void 丈丁业丈丗专丕且东(DamageableObject 丏专专丏丌丒丑丗业) { }

	private void 丈七丅不专丐且丝丕(DamageableObject 丁下丝一且丆专上且, WorldPosIndicatonItem_Filling 丙丌丙丅世丅丗丆丈, string 丟不丐三且丒且丙丕, string 丄丐业下不万业丏丈) { }

	private void 上且与不丄丌三丟丄() { }

	private void 业下世世丘一且丕丟() { }

	private void 丛东上丌世东丝丌业(DamageableObject 丏专专丏丌丒丑丗业) { }

	private void 丞一专丁上上丗丕不() { }

}
