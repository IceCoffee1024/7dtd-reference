using System;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine.Scripting;

// Token: 0x02000715 RID: 1813
[Preserve]
public class MinEventActionBase : IMinEventAction
{
	// Token: 0x0600375F RID: 14175 RVA: 0x0016C475 File Offset: 0x0016A675
	public virtual void GetInfoStrings(ref List<string> list)
	{
		list.Add(this.EventType.ToStringCached<MinEventTypes>() + ": " + this.ToString());
		RequirementGroup requirements = this.Requirements;
		if (requirements == null)
		{
			return;
		}
		requirements.GetInfoStrings(ref list);
	}

	// Token: 0x06003760 RID: 14176 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void Execute(MinEventParams _params)
	{
	}

	// Token: 0x06003761 RID: 14177 RVA: 0x0016C4AA File Offset: 0x0016A6AA
	public virtual bool CanExecute(MinEventTypes _eventType, MinEventParams _params)
	{
		return this.Requirements == null || this.Requirements.IsValid(_params);
	}

	// Token: 0x06003762 RID: 14178 RVA: 0x0016C4C4 File Offset: 0x0016A6C4
	public virtual bool ParseXmlAttribute(XAttribute _attribute)
	{
		string localName = _attribute.Name.LocalName;
		if (localName == "trigger")
		{
			this.EventType = EnumUtils.Parse<MinEventTypes>(_attribute.Value, false);
			return true;
		}
		if (!(localName == "delay"))
		{
			return false;
		}
		this.Delay = float.Parse(_attribute.Value);
		return true;
	}

	// Token: 0x06003763 RID: 14179 RVA: 0x0016C524 File Offset: 0x0016A724
	public static MinEventActionBase ParseAction(XElement _element)
	{
		if (!_element.HasAttribute("action"))
		{
			return null;
		}
		Type typeWithPrefix = ReflectionHelpers.GetTypeWithPrefix("MinEventAction", _element.GetAttribute("action"));
		if (typeWithPrefix == null)
		{
			Log.Out("Unable to find class: MinEventAction{0}", new object[] { _element.GetAttribute("action") });
			return null;
		}
		MinEventActionBase minEventActionBase = (MinEventActionBase)Activator.CreateInstance(typeWithPrefix);
		foreach (XAttribute xattribute in _element.Attributes())
		{
			minEventActionBase.ParseXmlAttribute(xattribute);
		}
		minEventActionBase.Requirements = RequirementBase.ParseRequirementGroup(_element);
		minEventActionBase.ParseXMLPostProcess();
		return minEventActionBase;
	}

	// Token: 0x06003764 RID: 14180 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void ParseXMLPostProcess()
	{
	}

	// Token: 0x04002C89 RID: 11401
	public MinEventTypes EventType;

	// Token: 0x04002C8A RID: 11402
	public float Delay;

	// Token: 0x04002C8B RID: 11403
	[PublicizedFrom(EAccessModifier.Protected)]
	public RequirementGroup Requirements;
}
