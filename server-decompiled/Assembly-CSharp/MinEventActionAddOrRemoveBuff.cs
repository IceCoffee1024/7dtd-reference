using System;
using UnityEngine.Scripting;

// Token: 0x020006DB RID: 1755
[Preserve]
public class MinEventActionAddOrRemoveBuff : MinEventActionAddBuff
{
	// Token: 0x0600368E RID: 13966 RVA: 0x00167A1F File Offset: 0x00165C1F
	public override bool CanExecute(MinEventTypes _eventType, MinEventParams _params)
	{
		this.isAdd = base.CanExecute(_eventType, _params);
		return true;
	}

	// Token: 0x0600368F RID: 13967 RVA: 0x00167A30 File Offset: 0x00165C30
	public override void Execute(MinEventParams _params)
	{
		if (this.isAdd)
		{
			base.Execute(_params);
			return;
		}
		base.Remove(_params);
	}

	// Token: 0x04002BD5 RID: 11221
	[PublicizedFrom(EAccessModifier.Private)]
	public bool isAdd;
}
