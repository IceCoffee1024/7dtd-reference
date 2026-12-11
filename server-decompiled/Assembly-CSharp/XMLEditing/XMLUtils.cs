using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace XMLEditing
{
	// Token: 0x020016A3 RID: 5795
	public static class XMLUtils
	{
		// Token: 0x170015FB RID: 5627
		// (get) Token: 0x0600B563 RID: 46435 RVA: 0x0043E2D7 File Offset: 0x0043C4D7
		public static string DefaultBlocksFilePath
		{
			get
			{
				return GameIO.GetGameDir("Data/Config") + "/blocks.xml";
			}
		}

		// Token: 0x0600B564 RID: 46436 RVA: 0x0043E2F0 File Offset: 0x0043C4F0
		public static XDocument LoadXDocument(string filePath)
		{
			XDocument xdocument;
			using (Stream stream = SdFile.OpenRead(filePath))
			{
				xdocument = XDocument.Load(stream, LoadOptions.PreserveWhitespace);
			}
			return xdocument;
		}

		// Token: 0x0600B565 RID: 46437 RVA: 0x0043E32C File Offset: 0x0043C52C
		public static XElement SetArray(XElement _element, string _arrayName)
		{
			XElement xelement = (from e in _element.Elements(XNames.array)
				where e.GetAttribute(XNames.name) == _arrayName
				select e).FirstOrDefault<XElement>();
			if (xelement == null)
			{
				xelement = new XElement(XNames.array, new XAttribute(XNames.name, _arrayName));
				_element.Add("\t");
				_element.Add(xelement);
				_element.Add("\r\n");
				_element.Add("\t");
			}
			return xelement;
		}

		// Token: 0x0600B566 RID: 46438 RVA: 0x0043E3B0 File Offset: 0x0043C5B0
		public static XElement SetProperty(XElement _element, string _propertyName, XName _attribName, string _value)
		{
			XElement xelement = (from e in _element.Elements(XNames.property)
				where e.GetAttribute(XNames.name) == _propertyName
				select e).FirstOrDefault<XElement>();
			if (xelement == null)
			{
				xelement = new XElement(XNames.property, new XAttribute(XNames.name, _propertyName));
				_element.Add("\t");
				_element.Add(xelement);
				_element.Add("\r\n");
				_element.Add("\t");
			}
			xelement.SetAttributeValue(_attribName, _value);
			return xelement;
		}

		// Token: 0x0600B567 RID: 46439 RVA: 0x0043E43C File Offset: 0x0043C63C
		public static bool IsChildOf(this XElement element, XElement parent)
		{
			for (XElement xelement = element; xelement != null; xelement = xelement.Parent)
			{
				if (xelement == parent)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600B568 RID: 46440 RVA: 0x0043E460 File Offset: 0x0043C660
		public static void SaveXDocument(XDocument doc, string filePath, bool omitXmlDeclaration = false)
		{
			using (Stream stream = SdFile.Create(filePath))
			{
				using (XmlWriter xmlWriter = XmlWriter.Create(stream, new XmlWriterSettings
				{
					Encoding = Encoding.UTF8,
					Indent = true,
					IndentChars = "\t",
					NewLineChars = "\r\n",
					NewLineHandling = NewLineHandling.Replace,
					OmitXmlDeclaration = omitXmlDeclaration
				}))
				{
					doc.WriteTo(xmlWriter);
				}
			}
		}

		// Token: 0x0600B569 RID: 46441 RVA: 0x0043E4F4 File Offset: 0x0043C6F4
		public static void CleanAndRepairBlocksXML()
		{
			string text = SdFile.ReadAllText(XMLUtils.DefaultBlocksFilePath);
			string text2 = "<block [^>]*>[\\s\\S]*?</block>";
			text = Regex.Replace(text, text2, (Match m) => Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(Regex.Replace(m.Value, "\r\n\\s*\r\n", "\r\n"), "/>\r\n\t(\t)?(<property name=\"(ModelOffset|OversizedBounds)\")", "/>\r\n\t$2"), "\r\n\t</block>", "\r\n</block>"), "\r\n\t <!--[\\s\\S]*?-->\r\n", "\r\n"), "(name=\"MeshDamage\" value=\")([^\"]+)\"", delegate(Match match)
			{
				string text3 = Regex.Replace(match.Groups[2].Value, " {2,3}", "\r\n\t\t");
				return match.Groups[1].Value + text3 + "\"";
			}), " />", "/>"), RegexOptions.Singleline);
			SdFile.WriteAllText(XMLUtils.DefaultBlocksFilePath, text);
		}

		// Token: 0x0600B56A RID: 46442 RVA: 0x0043E548 File Offset: 0x0043C748
		public static HashSet<string> ParseStringList(string targetListString, char separator)
		{
			string[] array = targetListString.Split(new char[] { separator }, StringSplitOptions.RemoveEmptyEntries);
			HashSet<string> hashSet = new HashSet<string>();
			string[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				string text = array2[i].Trim();
				hashSet.Add(text);
			}
			return hashSet;
		}

		// Token: 0x0600B56B RID: 46443 RVA: 0x0043E590 File Offset: 0x0043C790
		public static HashSet<string> GetReplacementBlockNames(HashSet<string> targetNames)
		{
			XElement root = XMLUtils.LoadXDocument(GameIO.GetGameDir("Data/Config") + "/blockplaceholders.xml").Root;
			if (root == null || !root.HasElements)
			{
				throw new Exception("No element <blockplaceholders> found!");
			}
			Dictionary<string, XElement> dictionary = new CaseInsensitiveStringDictionary<XElement>();
			foreach (XElement xelement in root.Elements("placeholder"))
			{
				string attribute = xelement.GetAttribute(XNames.name);
				dictionary[attribute] = xelement;
			}
			HashSet<string> hashSet = new HashSet<string>();
			foreach (string text in targetNames)
			{
				string text2 = text.Trim();
				XElement xelement2;
				if (dictionary.TryGetValue(text2, out xelement2))
				{
					foreach (XElement xelement3 in xelement2.Elements(XNames.block))
					{
						hashSet.Add(xelement3.GetAttribute(XNames.name).Trim());
					}
				}
			}
			return hashSet;
		}

		// Token: 0x0600B56C RID: 46444 RVA: 0x0043E6D8 File Offset: 0x0043C8D8
		public static bool AllAttributesAreEqual(XElement elementA, XElement elementB, StringComparison comparisonType)
		{
			if (elementB.Attributes().Count<XAttribute>() != elementA.Attributes().Count<XAttribute>())
			{
				return false;
			}
			foreach (XAttribute xattribute in elementA.Attributes())
			{
				XAttribute xattribute2 = elementB.Attribute(xattribute.Name);
				if (xattribute2 == null)
				{
					return false;
				}
				string text = xattribute.Value.Trim();
				string text2 = xattribute2.Value.Trim();
				if (!string.Equals(text, text2, comparisonType))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600B56D RID: 46445 RVA: 0x0043E778 File Offset: 0x0043C978
		public static void PopulateReplacementMap(Dictionary<string, HashSet<string>> replacementMap)
		{
			replacementMap.Clear();
			XElement root = XMLUtils.LoadXDocument(GameIO.GetGameDir("Data/Config") + "/blockplaceholders.xml").Root;
			if (root == null || !root.HasElements)
			{
				throw new Exception("No element <blockplaceholders> found!");
			}
			foreach (XElement xelement in root.Elements("placeholder"))
			{
				string text = xelement.GetAttribute(XNames.name).Trim();
				HashSet<string> hashSet = new HashSet<string>();
				replacementMap[text] = hashSet;
				foreach (XElement xelement2 in xelement.Elements(XNames.block))
				{
					hashSet.Add(xelement2.GetAttribute(XNames.name).Trim());
				}
			}
		}

		// Token: 0x040087D5 RID: 34773
		public const string IndentChars = "\t";

		// Token: 0x040087D6 RID: 34774
		public const string NewLineChars = "\r\n";
	}
}
