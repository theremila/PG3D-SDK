namespace System.Xml;

internal class XmlElementListEnumerator : IEnumerator
{
	private XmlElementList list; //Field offset: 0x10
	private XmlNode curElem; //Field offset: 0x18
	private int changeCount; //Field offset: 0x20

	public override object Current
	{
		 get { } //Length: 5
	}

	public XmlElementListEnumerator(XmlElementList list) { }

	public override object get_Current() { }

	public override bool MoveNext() { }

	public override void Reset() { }

}
