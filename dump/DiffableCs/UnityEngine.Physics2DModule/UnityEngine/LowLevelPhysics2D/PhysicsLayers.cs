namespace UnityEngine.LowLevelPhysics2D;

[IsReadOnly]
public struct PhysicsLayers
{
	internal class LayerNames : ISerializationCallbackReceiver
	{
		[SerializeField]
		internal String[] m_Names; //Field offset: 0x10
		private Dictionary<String, Int32> m_NameMap; //Field offset: 0x18

		internal static LayerNames DefaultLayerNames
		{
			internal get { } //Length: 291
		}

		private Dictionary<String, Int32> NameMap
		{
			private get { } //Length: 127
		}

		private String[] Names
		{
			private get { } //Length: 97
		}

		public LayerNames() { }

		internal static LayerNames get_DefaultLayerNames() { }

		private Dictionary<String, Int32> get_NameMap() { }

		private String[] get_Names() { }

		public override void OnAfterDeserialize() { }

		public override void OnBeforeSerialize() { }

	}


}
