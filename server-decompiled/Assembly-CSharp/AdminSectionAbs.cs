using System;
using System.Xml;

// Token: 0x0200008D RID: 141
public abstract class AdminSectionAbs
{
	// Token: 0x060002B8 RID: 696 RVA: 0x0001503C File Offset: 0x0001323C
	[PublicizedFrom(EAccessModifier.Protected)]
	public AdminSectionAbs(AdminTools _parent, string _sectionTypeName)
	{
		this.Parent = _parent;
		this.SectionTypeName = _sectionTypeName;
	}

	// Token: 0x060002B9 RID: 697
	public abstract void Clear();

	// Token: 0x060002BA RID: 698 RVA: 0x00015054 File Offset: 0x00013254
	public virtual void Parse(XmlNode _parentNode)
	{
		foreach (object obj in _parentNode.ChildNodes)
		{
			XmlNode xmlNode = (XmlNode)obj;
			if (xmlNode.NodeType != XmlNodeType.Comment)
			{
				if (xmlNode.NodeType != XmlNodeType.Element)
				{
					Log.Warning("Unexpected XML node found in '" + this.SectionTypeName + "' section: " + xmlNode.OuterXml);
				}
				else
				{
					XmlElement xmlElement = (XmlElement)xmlNode;
					this.ParseElement(xmlElement);
				}
			}
		}
	}

	// Token: 0x060002BB RID: 699
	[PublicizedFrom(EAccessModifier.Protected)]
	public abstract void ParseElement(XmlElement _childElement);

	// Token: 0x060002BC RID: 700
	public abstract void Save(XmlElement _root);

	// Token: 0x04000360 RID: 864
	[PublicizedFrom(EAccessModifier.Protected)]
	public readonly AdminTools Parent;

	// Token: 0x04000361 RID: 865
	public readonly string SectionTypeName;
}
