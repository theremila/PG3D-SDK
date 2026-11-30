namespace PuppeteerSharp.Messaging;

internal class AccessibilityGetFullAXTreeResponse
{
	internal class AXTreeNode
	{
		[CompilerGenerated]
		private AXTreePropertyValue <Role>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private object <BackendDOMNodeId>k__BackingField; //Field offset: 0x18

		public object BackendDOMNodeId
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		public AXTreePropertyValue Role
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		[CompilerGenerated]
		public object get_BackendDOMNodeId() { }

		[CompilerGenerated]
		public AXTreePropertyValue get_Role() { }

	}

	internal class AXTreePropertyValue
	{
		[CompilerGenerated]
		private JToken <Value>k__BackingField; //Field offset: 0x10

		public JToken Value
		{
			[CompilerGenerated]
			 get { } //Length: 5
		}

		[CompilerGenerated]
		public JToken get_Value() { }

	}


}
