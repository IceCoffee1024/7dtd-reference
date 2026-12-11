using System;
using System.Globalization;
using System.Xml.Linq;

// Token: 0x020006CA RID: 1738
public class EffectGroupDescription
{
	// Token: 0x17000583 RID: 1411
	// (get) Token: 0x06003658 RID: 13912 RVA: 0x00165816 File Offset: 0x00163A16
	public string GetDescriptionKey
	{
		get
		{
			return this.DescriptionKey;
		}
	}

	// Token: 0x17000584 RID: 1412
	// (get) Token: 0x06003659 RID: 13913 RVA: 0x0016581E File Offset: 0x00163A1E
	public string Description
	{
		get
		{
			if (Localization.Exists(this.DescriptionKey, false))
			{
				return Localization.Get(this.DescriptionKey, false, null);
			}
			return this.CustomDescription;
		}
	}

	// Token: 0x17000585 RID: 1413
	// (get) Token: 0x0600365A RID: 13914 RVA: 0x00165842 File Offset: 0x00163A42
	public string LongDescription
	{
		get
		{
			return Localization.Get(this.LongDescriptionKey, false, null);
		}
	}

	// Token: 0x0600365B RID: 13915 RVA: 0x00165851 File Offset: 0x00163A51
	public EffectGroupDescription(int _minLevel, int _maxLevel, string _desc_key, string _description, string _long_desc_key)
	{
		this.MinLevel = _minLevel;
		this.MaxLevel = _maxLevel;
		this.DescriptionKey = _desc_key;
		this.CustomDescription = _description;
		this.LongDescriptionKey = _long_desc_key;
	}

	// Token: 0x0600365C RID: 13916 RVA: 0x00165880 File Offset: 0x00163A80
	public static EffectGroupDescription ParseDescription(XElement _element)
	{
		if (!_element.HasAttribute("level") || (!_element.HasAttribute("desc_key") && !_element.HasAttribute("desc_base")))
		{
			return null;
		}
		int num2;
		int num;
		if (_element.GetAttribute("level").Contains(","))
		{
			string[] array = _element.GetAttribute("level").Split(',', StringSplitOptions.None);
			if (array.Length < 1)
			{
				return null;
			}
			if (array.Length == 1)
			{
				num = (num2 = StringParsers.ParseSInt32(array[0], 0, -1, NumberStyles.Integer));
			}
			else
			{
				num2 = StringParsers.ParseSInt32(array[0], 0, -1, NumberStyles.Integer);
				num = StringParsers.ParseSInt32(array[1], 0, -1, NumberStyles.Integer);
			}
		}
		else
		{
			num = (num2 = StringParsers.ParseSInt32(_element.GetAttribute("level"), 0, -1, NumberStyles.Integer));
		}
		return new EffectGroupDescription(num2, num, _element.GetAttribute("desc_key"), _element.GetAttribute("desc_base"), _element.HasAttribute("long_desc_key") ? _element.GetAttribute("long_desc_key") : "");
	}

	// Token: 0x04002BA8 RID: 11176
	public readonly int MinLevel;

	// Token: 0x04002BA9 RID: 11177
	public readonly int MaxLevel;

	// Token: 0x04002BAA RID: 11178
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly string DescriptionKey;

	// Token: 0x04002BAB RID: 11179
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly string CustomDescription;

	// Token: 0x04002BAC RID: 11180
	public readonly string LongDescriptionKey;
}
