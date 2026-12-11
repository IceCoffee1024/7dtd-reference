using System;
using System.Xml.Linq;
using SandboxOptions;
using UnityEngine.Scripting;

// Token: 0x020006C0 RID: 1728
[Preserve]
public class SandboxOptionBool : RequirementBase
{
	// Token: 0x06003628 RID: 13864 RVA: 0x00163F33 File Offset: 0x00162133
	public override bool IsValid(MinEventParams _params)
	{
		if (!base.IsValid(_params))
		{
			return false;
		}
		if (SandboxOptionManager.GetBool(this.Option))
		{
			return !this.invert;
		}
		return this.invert;
	}

	// Token: 0x06003629 RID: 13865 RVA: 0x00163F60 File Offset: 0x00162160
	public override bool ParseXAttribute(XAttribute _attribute)
	{
		bool flag = base.ParseXAttribute(_attribute);
		if (!flag && _attribute.Name.LocalName == "option")
		{
			this.Option = Enum.Parse<global::SandboxOptions.SandboxOptions>(_attribute.Value);
			return true;
		}
		return flag;
	}

	// Token: 0x04002B88 RID: 11144
	[PublicizedFrom(EAccessModifier.Protected)]
	public global::SandboxOptions.SandboxOptions Option = global::SandboxOptions.SandboxOptions.BiomeProgression;
}
