using System;
using System.Xml;
using System.Xml.Linq;

// Token: 0x02001531 RID: 5425
public class XmlPatchException : Exception
{
	// Token: 0x0600AA39 RID: 43577 RVA: 0x003F6C10 File Offset: 0x003F4E10
	public XmlPatchException(XElement _patchElement, string _patchMethodName, string _message)
		: this(XmlPatchException.buildMessage(_patchElement, _patchMethodName, _message))
	{
	}

	// Token: 0x0600AA3A RID: 43578 RVA: 0x003F6C20 File Offset: 0x003F4E20
	public XmlPatchException(XElement _patchElement, string _patchMethodName, string _message, Exception _innerException)
		: this(XmlPatchException.buildMessage(_patchElement, _patchMethodName, _message), _innerException)
	{
	}

	// Token: 0x0600AA3B RID: 43579 RVA: 0x003F6C34 File Offset: 0x003F4E34
	[PublicizedFrom(EAccessModifier.Private)]
	public static string buildMessage(XElement _patchElement, string _patchMethodName, string _message)
	{
		return string.Format("XML.{0} ({1}, line {2} at pos {3}): {4}", new object[]
		{
			_patchMethodName,
			_patchElement.GetXPath(),
			((IXmlLineInfo)_patchElement).LineNumber,
			((IXmlLineInfo)_patchElement).LinePosition,
			_message
		});
	}

	// Token: 0x0600AA3C RID: 43580 RVA: 0x003CA7BF File Offset: 0x003C89BF
	[PublicizedFrom(EAccessModifier.Private)]
	public XmlPatchException(string _message)
		: base(_message)
	{
	}

	// Token: 0x0600AA3D RID: 43581 RVA: 0x003CA7C8 File Offset: 0x003C89C8
	public XmlPatchException(string _message, Exception _innerException)
		: base(_message, _innerException)
	{
	}
}
