using System;
using System.Collections.Generic;

// Token: 0x02000449 RID: 1097
public class EAIItemTask : EAIBase
{
	// Token: 0x06002162 RID: 8546 RVA: 0x000C97D7 File Offset: 0x000C79D7
	public override void Init(EntityAlive _theEntity)
	{
		base.Init(_theEntity);
	}

	// Token: 0x06002163 RID: 8547 RVA: 0x000C97E0 File Offset: 0x000C79E0
	public override void SetData(Dictionary<string, string> data)
	{
		base.SetData(data);
	}

	// Token: 0x06002164 RID: 8548 RVA: 0x000C97E9 File Offset: 0x000C79E9
	public override bool CanExecute()
	{
		return !string.IsNullOrEmpty(this.ItemKey);
	}

	// Token: 0x06002165 RID: 8549 RVA: 0x000C97F9 File Offset: 0x000C79F9
	public override bool Continue()
	{
		return base.Continue();
	}

	// Token: 0x06002166 RID: 8550 RVA: 0x000C9801 File Offset: 0x000C7A01
	public override void Update()
	{
		base.Update();
	}

	// Token: 0x06002167 RID: 8551 RVA: 0x000C9809 File Offset: 0x000C7A09
	public override void Reset()
	{
		base.Reset();
	}

	// Token: 0x04001705 RID: 5893
	public string ItemKey;
}
