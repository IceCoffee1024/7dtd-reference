using System;
using System.Xml.Linq;
using UnityEngine.Scripting;

// Token: 0x0200070D RID: 1805
[Preserve]
public class MinEventActionSetPartActive : MinEventActionBase
{
	// Token: 0x06003743 RID: 14147 RVA: 0x0016BC9C File Offset: 0x00169E9C
	public override void Execute(MinEventParams _params)
	{
		bool flag = this.isActive;
		if (this.cVarName != null)
		{
			flag = _params.Self.GetCVar(this.cVarName) != 0f;
			if (this.isInvert)
			{
				flag = !flag;
			}
		}
		_params.Self.SetPartActive(this.partName, flag);
	}

	// Token: 0x06003744 RID: 14148 RVA: 0x0016BCF3 File Offset: 0x00169EF3
	public override bool CanExecute(MinEventTypes _eventType, MinEventParams _params)
	{
		return base.CanExecute(_eventType, _params) && _params.Self != null && _params.ItemValue != null && this.partName != null;
	}

	// Token: 0x06003745 RID: 14149 RVA: 0x0016BD20 File Offset: 0x00169F20
	public override bool ParseXmlAttribute(XAttribute _attribute)
	{
		bool flag = base.ParseXmlAttribute(_attribute);
		if (!flag)
		{
			string localName = _attribute.Name.LocalName;
			if (localName == "active")
			{
				if (_attribute.Value.Length >= 2 && _attribute.Value[0] == '@')
				{
					int num = 1;
					if (_attribute.Value[1] == '!')
					{
						num++;
						this.isInvert = true;
					}
					this.cVarName = _attribute.Value.Substring(num);
				}
				else
				{
					this.isActive = StringParsers.ParseBool(_attribute.Value, 0, -1, true);
				}
				return true;
			}
			if (localName == "part")
			{
				this.partName = _attribute.Value;
				return true;
			}
		}
		return flag;
	}

	// Token: 0x04002C60 RID: 11360
	[PublicizedFrom(EAccessModifier.Private)]
	public string partName;

	// Token: 0x04002C61 RID: 11361
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isActive;

	// Token: 0x04002C62 RID: 11362
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isInvert;

	// Token: 0x04002C63 RID: 11363
	[PublicizedFrom(EAccessModifier.Private)]
	public string cVarName;
}
