using System;
using UnityEngine.Scripting;

// Token: 0x0200106D RID: 4205
[Preserve]
public class XUiC_SignLayerType : XUiC_SignGridEntry
{
	// Token: 0x0600851F RID: 34079 RVA: 0x0032D8F4 File Offset: 0x0032BAF4
	public override void Init()
	{
		base.Init();
	}

	// Token: 0x06008520 RID: 34080 RVA: 0x0032D8FC File Offset: 0x0032BAFC
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool GetBindingValueInternal(ref string value, string bindingName)
	{
		return base.GetBindingValueInternal(ref value, bindingName);
	}

	// Token: 0x06008521 RID: 34081 RVA: 0x0032D90B File Offset: 0x0032BB0B
	public override bool ParseAttribute(string name, string value)
	{
		return base.ParseAttribute(name, value);
	}
}
