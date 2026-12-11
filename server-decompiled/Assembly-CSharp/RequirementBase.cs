using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.Linq;

// Token: 0x0200066A RID: 1642
public class RequirementBase : IRequirement
{
	// Token: 0x0600352A RID: 13610 RVA: 0x001600BB File Offset: 0x0015E2BB
	public virtual bool IsValid(MinEventParams _params)
	{
		if (this.cvarName != null)
		{
			this.value = _params.Self.Buffs.GetCustomVar(this.cvarName);
		}
		return true;
	}

	// Token: 0x0600352B RID: 13611 RVA: 0x001600E2 File Offset: 0x0015E2E2
	public string GetDescription()
	{
		return this.Description;
	}

	// Token: 0x0600352C RID: 13612 RVA: 0x001600EA File Offset: 0x0015E2EA
	public void SetDescription(string desc)
	{
		this.Description = desc;
	}

	// Token: 0x0600352D RID: 13613 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void GetInfoStrings(ref List<string> list)
	{
	}

	// Token: 0x0600352E RID: 13614 RVA: 0x001600F4 File Offset: 0x0015E2F4
	public virtual bool ParseXAttribute(XAttribute _attribute)
	{
		string localName = _attribute.Name.LocalName;
		if (localName == "operation")
		{
			this.operation = EnumUtils.Parse<RequirementBase.OperationTypes>(_attribute.Value, true);
			return true;
		}
		if (localName == "value")
		{
			string text = _attribute.Value;
			if (text.Length > 0)
			{
				if (text[0] == '@')
				{
					this.cvarName = text.Substring(1);
				}
				else
				{
					this.value = StringParsers.ParseFloat(text, 0, -1, NumberStyles.Any);
				}
			}
			return true;
		}
		if (!(localName == "invert"))
		{
			return false;
		}
		this.invert = StringParsers.ParseBool(_attribute.Value, 0, -1, true);
		return true;
	}

	// Token: 0x0600352F RID: 13615 RVA: 0x001601A0 File Offset: 0x0015E3A0
	[PublicizedFrom(EAccessModifier.Protected)]
	public static bool compareValues(float _valueA, RequirementBase.OperationTypes _operation, float _valueB)
	{
		switch (_operation)
		{
		case RequirementBase.OperationTypes.Equals:
		case RequirementBase.OperationTypes.EQ:
		case RequirementBase.OperationTypes.E:
			return _valueA == _valueB;
		case RequirementBase.OperationTypes.NotEquals:
		case RequirementBase.OperationTypes.NEQ:
		case RequirementBase.OperationTypes.NE:
			return _valueA != _valueB;
		case RequirementBase.OperationTypes.Less:
		case RequirementBase.OperationTypes.LessThan:
		case RequirementBase.OperationTypes.LT:
			return _valueA < _valueB;
		case RequirementBase.OperationTypes.Greater:
		case RequirementBase.OperationTypes.GreaterThan:
		case RequirementBase.OperationTypes.GT:
			return _valueA > _valueB;
		case RequirementBase.OperationTypes.LessOrEqual:
		case RequirementBase.OperationTypes.LessThanOrEqualTo:
		case RequirementBase.OperationTypes.LTE:
			return _valueA <= _valueB;
		case RequirementBase.OperationTypes.GreaterOrEqual:
		case RequirementBase.OperationTypes.GreaterThanOrEqualTo:
		case RequirementBase.OperationTypes.GTE:
			return _valueA >= _valueB;
		default:
			return false;
		}
	}

	// Token: 0x06003530 RID: 13616 RVA: 0x00160228 File Offset: 0x0015E428
	public static IRequirement ParseRequirement(XElement _element)
	{
		string text = _element.GetAttribute("name");
		if (text.Length == 0)
		{
			return null;
		}
		bool flag = text[0] == '!';
		if (flag)
		{
			text = text.Substring(1);
		}
		Type type = Type.GetType(text);
		if (type == null)
		{
			return null;
		}
		RequirementBase requirementBase = (RequirementBase)Activator.CreateInstance(type);
		requirementBase.invert = flag;
		string attribute = _element.GetAttribute("desc_key");
		if (attribute.Length > 0)
		{
			requirementBase.SetDescription(Localization.Get(attribute, false, null));
		}
		foreach (XAttribute xattribute in _element.Attributes())
		{
			requirementBase.ParseXAttribute(xattribute);
		}
		return requirementBase;
	}

	// Token: 0x06003531 RID: 13617 RVA: 0x00160300 File Offset: 0x0015E500
	public static RequirementGroup ParseRequirementGroup(XElement _element)
	{
		RequirementGroup.Op op = RequirementGroup.Op.And;
		if (_element.GetAttribute("op").EqualsCaseInsensitive("or"))
		{
			op = RequirementGroup.Op.Or;
		}
		else if (_element.GetAttribute("compare_type").EqualsCaseInsensitive("or"))
		{
			op = RequirementGroup.Op.Or;
		}
		List<IRequirement> list = null;
		foreach (XElement xelement in _element.Elements("requirement"))
		{
			IRequirement requirement = RequirementBase.ParseRequirement(xelement);
			if (requirement != null)
			{
				if (list == null)
				{
					list = new List<IRequirement>();
				}
				list.Add(requirement);
			}
		}
		List<RequirementGroup> list2 = null;
		foreach (XElement xelement2 in _element.Elements("requirement_group"))
		{
			RequirementGroup requirementGroup = RequirementBase.ParseRequirementGroup(xelement2);
			if (requirementGroup != null)
			{
				if (list2 == null)
				{
					list2 = new List<RequirementGroup>();
				}
				list2.Add(requirementGroup);
			}
		}
		foreach (XElement xelement3 in _element.Elements("requirements"))
		{
			RequirementGroup requirementGroup2 = RequirementBase.ParseRequirementGroup(xelement3);
			if (requirementGroup2 != null)
			{
				if (list2 == null)
				{
					list2 = new List<RequirementGroup>();
				}
				list2.Add(requirementGroup2);
			}
		}
		RequirementGroup requirementGroup3 = null;
		bool flag = list != null;
		bool flag2 = list2 != null;
		if (!flag && flag2 && list2.Count == 1)
		{
			requirementGroup3 = list2[0];
		}
		else if (flag || flag2)
		{
			requirementGroup3 = new RequirementGroup(op, list, list2);
		}
		return requirementGroup3;
	}

	// Token: 0x06003532 RID: 13618 RVA: 0x001604B0 File Offset: 0x0015E6B0
	public string GetInfoString()
	{
		if (this.Description != null)
		{
			return this.Description;
		}
		List<string> list = new List<string>();
		this.GetInfoStrings(ref list);
		if (list.Count > 0)
		{
			return list[0];
		}
		return null;
	}

	// Token: 0x04002B13 RID: 11027
	[PublicizedFrom(EAccessModifier.Protected)]
	public static readonly char[] commaSeparator = new char[] { ',' };

	// Token: 0x04002B14 RID: 11028
	[PublicizedFrom(EAccessModifier.Protected)]
	public RequirementBase.OperationTypes operation;

	// Token: 0x04002B15 RID: 11029
	[PublicizedFrom(EAccessModifier.Protected)]
	public string cvarName;

	// Token: 0x04002B16 RID: 11030
	public bool invert;

	// Token: 0x04002B17 RID: 11031
	[PublicizedFrom(EAccessModifier.Protected)]
	public float value;

	// Token: 0x04002B18 RID: 11032
	public string Description;

	// Token: 0x0200066B RID: 1643
	[PublicizedFrom(EAccessModifier.Protected)]
	public enum OperationTypes
	{
		// Token: 0x04002B1A RID: 11034
		None,
		// Token: 0x04002B1B RID: 11035
		Equals,
		// Token: 0x04002B1C RID: 11036
		EQ,
		// Token: 0x04002B1D RID: 11037
		E,
		// Token: 0x04002B1E RID: 11038
		NotEquals,
		// Token: 0x04002B1F RID: 11039
		NEQ,
		// Token: 0x04002B20 RID: 11040
		NE,
		// Token: 0x04002B21 RID: 11041
		Less,
		// Token: 0x04002B22 RID: 11042
		LessThan,
		// Token: 0x04002B23 RID: 11043
		LT,
		// Token: 0x04002B24 RID: 11044
		Greater,
		// Token: 0x04002B25 RID: 11045
		GreaterThan,
		// Token: 0x04002B26 RID: 11046
		GT,
		// Token: 0x04002B27 RID: 11047
		LessOrEqual,
		// Token: 0x04002B28 RID: 11048
		LessThanOrEqualTo,
		// Token: 0x04002B29 RID: 11049
		LTE,
		// Token: 0x04002B2A RID: 11050
		GreaterOrEqual,
		// Token: 0x04002B2B RID: 11051
		GreaterThanOrEqualTo,
		// Token: 0x04002B2C RID: 11052
		GTE
	}
}
