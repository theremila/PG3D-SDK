namespace System.Xml;

internal class XmlElementListListener
{
	private WeakReference elemList; //Field offset: 0x10
	private XmlDocument doc; //Field offset: 0x18
	private XmlNodeChangedEventHandler nodeChangeHandler; //Field offset: 0x20

	internal XmlElementListListener(XmlDocument doc, XmlElementList elemList) { }

	private void OnListChanged(object sender, XmlNodeChangedEventArgs args) { }

	internal void Unregister() { }

}
