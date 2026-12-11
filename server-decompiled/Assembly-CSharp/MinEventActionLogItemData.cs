using System;
using UnityEngine.Scripting;

// Token: 0x020006E4 RID: 1764
[Preserve]
public class MinEventActionLogItemData : MinEventActionBase
{
	// Token: 0x060036AD RID: 13997 RVA: 0x001681A8 File Offset: 0x001663A8
	public override void Execute(MinEventParams _params)
	{
		if (_params.Self.inventory.holdingItem == null)
		{
			return;
		}
		Log.Out("Debug Item: '{0}' Tags: {1}", new object[]
		{
			_params.Self.inventory.holdingItem.GetItemName(),
			_params.Self.inventory.holdingItem.ItemTags.ToString()
		});
	}

	// Token: 0x04002BED RID: 11245
	[PublicizedFrom(EAccessModifier.Private)]
	public string message;
}
