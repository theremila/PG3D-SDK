//Type is in global namespace

[CreateAssetMenu(fileName = "WeaponSkinSettings", menuName = "Rilisoft/SO/Weapon Skin Settings")]
public class WeaponSkinSettings : ScriptableObject
{
	[CompilerGenerated]
	private sealed class 丁丑丐丅三丛丝丏丆 : IEnumerable<String>, IEnumerable, IEnumerator<String>, IEnumerator, IDisposable
	{
		private int <>1__state; //Field offset: 0x10
		private string <>2__current; //Field offset: 0x18
		private int <>l__initialThreadId; //Field offset: 0x20
		public WeaponSkinSettings <>4__this; //Field offset: 0x28
		private Enumerator<String> <>7__wrap1; //Field offset: 0x30

		private override string System.Collections.Generic.IEnumerator<System.String>.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		private override object System.Collections.IEnumerator.Current
		{
			[DebuggerHidden]
			private get { } //Length: 5
		}

		[DebuggerHidden]
		public 丁丑丐丅三丛丝丏丆(int <>1__state) { }

		private override bool MoveNext() { }

		[DebuggerHidden]
		private override IEnumerator<String> System.Collections.Generic.IEnumerable<System.String>.GetEnumerator() { }

		[DebuggerHidden]
		private override string System.Collections.Generic.IEnumerator<System.String>.get_Current() { }

		[DebuggerHidden]
		private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

		[DebuggerHidden]
		private override object System.Collections.IEnumerator.get_Current() { }

		[DebuggerHidden]
		private override void System.Collections.IEnumerator.Reset() { }

		[DebuggerHidden]
		private override void System.IDisposable.Dispose() { }

		private void 丛丘万业业七丗丙世() { }

	}

	[FormerlySerializedAs("materialNames_GENERATED")]
	[SerializeField]
	private List<String> materialPaths; //Field offset: 0x18
	[Header("Скин представляет собой отдельный префаб")]
	public bool IsAnotherWeapon; //Field offset: 0x20
	public string nameLocalizationKey; //Field offset: 0x28
	[SerializeField]
	private string skinBackgroundTexturePath; //Field offset: 0x30
	private string _name; //Field offset: 0x38
	private string _weaponPrefabName; //Field offset: 0x40
	private string _skinName; //Field offset: 0x48
	private string _weaponTag; //Field offset: 0x50
	private int _weaponIndex; //Field offset: 0x58

	internal bool AvailableForPurchase
	{
		internal get { } //Length: 192
	}

	public bool IsDefault
	{
		 get { } //Length: 167
	}

	internal 丑万丌丟七丙丈丕万 ItemWeapon
	{
		internal get { } //Length: 233
	}

	internal string Name
	{
		internal get { } //Length: 63
	}

	internal 七丈丂专丐丒丄专东 PurchasePrice
	{
		internal get { } //Length: 343
	}

	internal ItemRarity Rarity
	{
		internal get { } //Length: 207
	}

	internal int SkinIndex
	{
		internal get { } //Length: 72
	}

	public string SkinName
	{
		 get { } //Length: 105
	}

	internal int WeaponIndex
	{
		internal get { } //Length: 133
	}

	public string WeaponPrefabName
	{
		 get { } //Length: 105
	}

	internal string WeaponTag
	{
		internal get { } //Length: 208
	}

	public WeaponSkinSettings() { }

	internal bool get_AvailableForPurchase() { }

	public bool get_IsDefault() { }

	internal 丑万丌丟七丙丈丕万 get_ItemWeapon() { }

	internal string get_Name() { }

	internal 七丈丂专丐丒丄专东 get_PurchasePrice() { }

	internal ItemRarity get_Rarity() { }

	internal int get_SkinIndex() { }

	public string get_SkinName() { }

	internal int get_WeaponIndex() { }

	public string get_WeaponPrefabName() { }

	internal string get_WeaponTag() { }

	[IteratorStateMachine(typeof(丁丑丐丅三丛丝丏丆))]
	internal IEnumerable<String> 丅专丒丌万东不下不() { }

	internal List<Material> 万丆下丆丆一丕七世() { }

	private void 不丝与业三丞丒丅丟() { }

	internal string 丘丂丏与世与七丏世() { }

	internal Texture 丝丗上且丘丆上丛七() { }

	internal GameObject 丞与上丒丕丌七且丞() { }

}
