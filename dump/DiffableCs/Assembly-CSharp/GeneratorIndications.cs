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

	private class 丆丛七丁丅丏丂业丗
	{
		public DamageableObject 上下专七丆丙丞丄与; //Field offset: 0x10
		public WorldPosIndicatonItem_Filling 丐丘与上七丐丄且丑; //Field offset: 0x18
		public string 丗专东丂丕丅丐东且; //Field offset: 0x20
		public string 丛丏三下丅丙丞丗丝; //Field offset: 0x28
		public float 七丐丈丛丄丁丂丒上; //Field offset: 0x30
		public bool 且东与丁三丑丂丝与; //Field offset: 0x34
		public bool 不专专丏七丞丞东丛; //Field offset: 0x35
		public float 万丞丌丗与丕丑丈且; //Field offset: 0x38

		public 丆丛七丁丅丏丂业丗() { }

	}

	private Color 丕下丅且丅丗丆丁丝; //Field offset: 0x50
	private Color 丘东专丑七丗丌业世; //Field offset: 0x60
	[SerializeField]
	private List<GeneratorPoints> _listGeneratorPoints; //Field offset: 0x70
	private bool 上东丟业丑丈丝丕业; //Field offset: 0x78
	private List<丆丛七丁丅丏丂业丗> 丆不丗不业且不丐丌; //Field offset: 0x80
	[SerializeField]
	private float deleyTimeChangeColor; //Field offset: 0x88
	[SerializeField]
	private float timeToHidePoint; //Field offset: 0x8C

	public GeneratorIndications() { }

	private void Awake() { }

	private void OnDestroy() { }

	private void Update() { }

	private void 丅丛不万丈丁丑丒下() { }

	private void 万一丗三七丂与丏丆(DamageableObject 上下专七丆丙丞丄与) { }

	private void 下丁丄上丄丂丌丒丅(DamageableObject 丞丏丑丆东丘七不丁, WorldPosIndicatonItem_Filling 丄不丄丗上下丄世丅, string 上丅丟丂丌东丛下丝, string 丛丏三下丅丙丞丗丝) { }

	private void 丏丝丆七丙丟业丑丆() { }

	private void 丐东丅七东一丕且丒() { }

	private void 丒丒丙丑七丟丈丈与() { }

	private void 丞东业丂七业七一丌(DamageableObject 上下专七丆丙丞丄与) { }

}
