using System;
using Audio;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000596 RID: 1430
[Preserve]
public class ItemActionActivate : ItemAction
{
	// Token: 0x06002F42 RID: 12098 RVA: 0x00129DDC File Offset: 0x00127FDC
	public override void ExecuteAction(ItemActionData _actionData, bool _bReleased)
	{
		if (!_bReleased)
		{
			return;
		}
		if (Time.time - _actionData.lastUseTime < this.Delay)
		{
			return;
		}
		_actionData.lastUseTime = Time.time;
		EntityAlive holdingEntity = _actionData.invData.holdingEntity;
		if (EffectManager.GetValue(PassiveEffects.DisableItem, holdingEntity.inventory.holdingItemItemValue, 0f, holdingEntity, null, _actionData.invData.item.ItemTags, true, true, true, true, true, 1, true, false) > 0f)
		{
			_actionData.lastUseTime = Time.time + 1f;
			Manager.PlayInsidePlayerHead("twitch_no_attack", -1, 0f, false, false);
			return;
		}
		if (this.soundStart != null)
		{
			_actionData.invData.holdingEntity.PlayOneShot(this.soundStart, this.Sound_in_head, false, false, null, 1f);
		}
		_actionData.invData.holdingEntity.inventory.holdingItem.OnHoldingItemActivated(_actionData.invData.holdingEntity.inventory.holdingItemData);
	}

	// Token: 0x06002F43 RID: 12099 RVA: 0x00010C96 File Offset: 0x0000EE96
	public override bool AllowConcurrentActions()
	{
		return false;
	}

	// Token: 0x06002F44 RID: 12100 RVA: 0x00129ED3 File Offset: 0x001280D3
	public override bool IsActionRunning(ItemActionData _actionData)
	{
		return _actionData.HasExecuted;
	}

	// Token: 0x06002F45 RID: 12101 RVA: 0x00129EDB File Offset: 0x001280DB
	public override void CancelAction(ItemActionData _actionData)
	{
		base.CancelAction(_actionData);
		_actionData.HasExecuted = false;
		_actionData.lastUseTime = Time.time;
	}
}
