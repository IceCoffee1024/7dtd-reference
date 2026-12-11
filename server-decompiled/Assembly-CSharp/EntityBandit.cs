using System;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x0200048D RID: 1165
[Preserve]
public class EntityBandit : EntityHuman
{
	// Token: 0x0600241C RID: 9244 RVA: 0x000DAB92 File Offset: 0x000D8D92
	public override void InitInventory()
	{
		if (this.inventory == null)
		{
			this.inventory = new Inventory(this, 8);
		}
	}

	// Token: 0x0600241D RID: 9245 RVA: 0x000DABAC File Offset: 0x000D8DAC
	public override void PostInit()
	{
		string @string = EntityClass.list[this.entityClass].Properties.GetString(EntityClass.PropHandItem);
		if (@string.Length > 0)
		{
			base.SetInventorySlots(@string);
		}
		if (this.inventory.GetItem(0).IsEmpty())
		{
			ItemValue bareHandItemValue = base.Hand.BareHandItemValue;
			bareHandItemValue.Quality = (ushort)this.rand.RandomRange(1, 3);
			bareHandItemValue.UseTimes = (float)bareHandItemValue.MaxUseTimes * 0.7f - 1f;
			this.inventory.SetItem(0, bareHandItemValue, 1);
		}
		int num = 1;
		if (!this.inventory.GetItem(num).IsEmpty())
		{
			this.inventory.SetHoldingItemIdx(num);
		}
		if (this.moveHelper != null)
		{
			this.moveHelper.CanOpenDoors = true;
		}
	}

	// Token: 0x0600241E RID: 9246 RVA: 0x000DAC78 File Offset: 0x000D8E78
	public override void OnAddedToWorld()
	{
		base.OnAddedToWorld();
	}

	// Token: 0x0600241F RID: 9247 RVA: 0x000DAC80 File Offset: 0x000D8E80
	public override void SetupHandItem()
	{
		this.ShowHoldingItem(true);
	}

	// Token: 0x06002420 RID: 9248 RVA: 0x000DAC8C File Offset: 0x000D8E8C
	public override bool UseHoldingItem(int _actionIndex, bool _isReleased)
	{
		if (!_isReleased)
		{
			ItemActionAttackData itemActionAttackData = this.inventory.holdingItemData.actionData[0] as ItemActionAttackData;
			if (itemActionAttackData != null)
			{
				ItemValue itemValue = itemActionAttackData.invData.itemValue;
				itemValue.UseTimes = (float)itemValue.MaxUseTimes * 0.8f - 1f;
				if (itemActionAttackData is ItemActionRanged.ItemActionDataRanged)
				{
					itemValue.Meta = 2;
				}
			}
		}
		return base.UseHoldingItem(_actionIndex, _isReleased);
	}

	// Token: 0x06002421 RID: 9249 RVA: 0x000DACF8 File Offset: 0x000D8EF8
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void updateTasks()
	{
		base.updateTasks();
		Vector3 vector;
		if (AIFocusAim.GetActiveFocus(this, this.focusAim, out vector))
		{
			base.SetLookPosition(vector);
		}
	}

	// Token: 0x06002422 RID: 9250 RVA: 0x000DAD22 File Offset: 0x000D8F22
	public override bool GetAimTarget(out Vector3 aimTarget)
	{
		return AIFocusAim.GetActiveFocus(this, this.focusAim, out aimTarget) || base.GetAimTarget(out aimTarget);
	}

	// Token: 0x06002423 RID: 9251 RVA: 0x000DAD3C File Offset: 0x000D8F3C
	public override bool GetHeadLookTarget(out Vector3 lookTarget)
	{
		return AIFocusAim.GetActiveFocus(this, this.focusAim, out lookTarget) || base.GetHeadLookTarget(out lookTarget);
	}

	// Token: 0x06002424 RID: 9252 RVA: 0x000DAD58 File Offset: 0x000D8F58
	public override bool CalcStrafeYawOffset(float _moveX, float _moveZ, ref float _desiredyaw, ref float _yawOffset)
	{
		float num;
		if (AIFocusBody.GetActiveFocus(this, this.focusBody, out num))
		{
			float num2 = Mathf.Atan2(_moveX, _moveZ) * 57.29578f;
			_desiredyaw = num;
			_yawOffset = MathUtils.NormalizeAxis(num2 - _desiredyaw);
			return true;
		}
		return false;
	}

	// Token: 0x0400199E RID: 6558
	public readonly AIFocus<AIFocusBody> focusBody = new AIFocus<AIFocusBody>(true);

	// Token: 0x0400199F RID: 6559
	public readonly AIFocus<AIFocusAim> focusAim = new AIFocus<AIFocusAim>(true);

	// Token: 0x0200048E RID: 1166
	[PublicizedFrom(EAccessModifier.Private)]
	public enum InvSlots
	{
		// Token: 0x040019A1 RID: 6561
		Melee,
		// Token: 0x040019A2 RID: 6562
		Ranged,
		// Token: 0x040019A3 RID: 6563
		Thrown,
		// Token: 0x040019A4 RID: 6564
		Heal
	}
}
