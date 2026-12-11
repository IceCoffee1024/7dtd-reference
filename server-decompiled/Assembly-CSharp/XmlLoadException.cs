using System;
using System.Xml;
using System.Xml.Linq;

// Token: 0x02001532 RID: 5426
public class XmlLoadException : Exception
{
	// Token: 0x0600AA3E RID: 43582 RVA: 0x003F6C80 File Offset: 0x003F4E80
	public XmlLoadException(string _xmlName, XElement _element, string _message)
		: this(XmlLoadException.buildMessage(_element, _xmlName, _message))
	{
	}

	// Token: 0x0600AA3F RID: 43583 RVA: 0x003F6C90 File Offset: 0x003F4E90
	public XmlLoadException(string _xmlName, XElement _element, string _message, Exception _innerException)
		: this(XmlLoadException.buildMessage(_element, _xmlName, _message), _innerException)
	{
	}

	// Token: 0x0600AA40 RID: 43584 RVA: 0x003F6CA4 File Offset: 0x003F4EA4
	[PublicizedFrom(EAccessModifier.Private)]
	public static string buildMessage(XElement _element, string _xmlName, string _message)
	{
		return string.Format("Error loading {0}: {1} (line {2} at pos {3})", new object[]
		{
			_xmlName,
			_message,
			((IXmlLineInfo)_element).LineNumber,
			((IXmlLineInfo)_element).LinePosition
		});
	}

	// Token: 0x0600AA41 RID: 43585 RVA: 0x003CA7BF File Offset: 0x003C89BF
	[PublicizedFrom(EAccessModifier.Private)]
	public XmlLoadException(string _message)
		: base(_message)
	{
	}

	// Token: 0x0600AA42 RID: 43586 RVA: 0x003CA7C8 File Offset: 0x003C89C8
	public XmlLoadException(string _message, Exception _innerException)
		: base(_message, _innerException)
	{
	}
}
