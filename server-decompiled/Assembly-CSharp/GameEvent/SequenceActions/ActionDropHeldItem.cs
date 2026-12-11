using System;
using Audio;
using Services.Analytics.Events;
using UnityEngine;
using UnityEngine.Scripting;

namespace GameEvent.SequenceActions
{
	// Token: 0x020019E9 RID: 6633
	[Preserve]
	public class ActionDropHeldItem : ActionBaseItemAction
	{
		// Token: 0x0600CB3C RID: 52028 RVA: 0x004A3510 File Offset: 0x004A1710
		public override bool CanPerform(Entity target)
		{
			EntityPlayer entityPlayer = target as EntityPlayer;
			return entityPlayer != null && !entityPlayer.inventory.holdingItemStack.IsEmpty();
		}

		// Token: 0x0600CB3D RID: 52029 RVA: 0x004A3540 File Offset: 0x004A1740
		public override void OnClientPerform(Entity target)
		{
			EntityAlive entityAlive = target as EntityAlive;
			if (entityAlive != null)
			{
				Inventory inventory = entityAlive.inventory;
				if (inventory.holdingItem != inventory.Hand.BareHandItem)
				{
					Vector3 dropPosition = entityAlive.GetDropPosition();
					ItemValue holdingItemItemValue = inventory.holdingItemItemValue;
					int count = inventory.holdingItemStack.count;
					GameManager.Instance.DropContentInLootContainerServer(entityAlive.entityId, "DroppedLootContainerTwitch", dropPosition, new ItemStack[] { inventory.holdingItemStack.Clone() }, false, null);
					entityAlive.AddUIHarvestingItem(new ItemStack(holdingItemItemValue.Clone(), -count), false);
					Manager.BroadcastPlay(entityAlive, this.DropSound, false, 1f);
					inventory.ToolBeltChangeType = new ToolBeltUsageEventData.ChangeTypes?(ToolBeltUsageEventData.ChangeTypes.TwitchAction);
					inventory.DecHoldingItem(count);
					inventory.ToolBeltChangeType = null;
				}
			}
		}

		// Token: 0x0600CB3E RID: 52030 RVA: 0x004A3615 File Offset: 0x004A1815
		public override void ParseProperties(DynamicProperties properties)
		{
			base.ParseProperties(properties);
			properties.ParseString(ActionDropHeldItem.PropDropSound, ref this.DropSound);
		}

		// Token: 0x0600CB3F RID: 52031 RVA: 0x004A362F File Offset: 0x004A182F
		[PublicizedFrom(EAccessModifier.Protected)]
		public override BaseAction CloneChildSettings()
		{
			return new ActionDropHeldItem
			{
				targetGroup = this.targetGroup,
				DropSound = this.DropSound
			};
		}

		// Token: 0x0400996E RID: 39278
		public string DropSound = "";

		// Token: 0x0400996F RID: 39279
		public static string PropDropSound = "drop_sound";
	}
}
