using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Scripting;

namespace GameEvent.SequenceActions
{
	// Token: 0x02001A32 RID: 6706
	[Preserve]
	public class ActionShuffleItems : ActionBaseClientAction
	{
		// Token: 0x0600CC7E RID: 52350 RVA: 0x004AADAC File Offset: 0x004A8FAC
		public override void OnClientPerform(Entity target)
		{
			EntityPlayer entityPlayer = target as EntityPlayer;
			if (entityPlayer != null)
			{
				GameManager.Instance.StartCoroutine(this.handleShuffle(entityPlayer));
			}
		}

		// Token: 0x0600CC7F RID: 52351 RVA: 0x004AADD5 File Offset: 0x004A8FD5
		[PublicizedFrom(EAccessModifier.Private)]
		public IEnumerator handleShuffle(EntityPlayer player)
		{
			while (player.inventory.IsHandBusy())
			{
				yield return new WaitForSeconds(0.25f);
			}
			List<ItemStack> list = new List<ItemStack>();
			if (this.itemLocations.Contains(ActionShuffleItems.ItemLocations.Toolbelt))
			{
				for (int i = 0; i < player.inventory.Length; i++)
				{
					list.Add(player.inventory.GetItem(i).Clone());
				}
			}
			if (this.itemLocations.Contains(ActionShuffleItems.ItemLocations.Backpack))
			{
				for (int j = 0; j < player.bag.SlotCount; j++)
				{
					list.Add(player.bag.ItemGrid[j].Clone());
				}
			}
			GameRandom random = GameEventManager.Current.Random;
			for (int k = 0; k < list.Count * 2; k++)
			{
				int num = random.RandomRange(list.Count);
				int num2 = random.RandomRange(list.Count);
				ItemStack itemStack = list[num];
				list[num] = list[num2];
				list[num2] = itemStack;
			}
			int num3 = 0;
			if (this.itemLocations.Contains(ActionShuffleItems.ItemLocations.Toolbelt))
			{
				Inventory inventory = player.inventory;
				for (int l = 0; l < inventory.Length; l++)
				{
					inventory.SetItem(l, list[num3++]);
				}
				player.bPlayerStatsChanged = true;
			}
			if (this.itemLocations.Contains(ActionShuffleItems.ItemLocations.Backpack))
			{
				for (int m = 0; m < player.bag.SlotCount; m++)
				{
					player.bag.ItemGrid[m] = list[num3++];
				}
				player.bPlayerStatsChanged = true;
			}
			yield break;
		}

		// Token: 0x0600CC80 RID: 52352 RVA: 0x004AADEC File Offset: 0x004A8FEC
		public override void ParseProperties(DynamicProperties properties)
		{
			base.ParseProperties(properties);
			ActionShuffleItems.ItemLocations itemLocations = ActionShuffleItems.ItemLocations.Toolbelt;
			if (properties.Values.ContainsKey(ActionShuffleItems.PropItemLocation))
			{
				string[] array = properties.Values[ActionShuffleItems.PropItemLocation].Split(',', StringSplitOptions.None);
				for (int i = 0; i < array.Length; i++)
				{
					if (Enum.TryParse<ActionShuffleItems.ItemLocations>(array[i], true, out itemLocations))
					{
						this.itemLocations.Add(itemLocations);
					}
				}
			}
		}

		// Token: 0x0600CC81 RID: 52353 RVA: 0x004AAE54 File Offset: 0x004A9054
		[PublicizedFrom(EAccessModifier.Protected)]
		public override BaseAction CloneChildSettings()
		{
			return new ActionShuffleItems
			{
				itemLocations = this.itemLocations,
				targetGroup = this.targetGroup
			};
		}

		// Token: 0x04009B06 RID: 39686
		[PublicizedFrom(EAccessModifier.Protected)]
		public List<ActionShuffleItems.ItemLocations> itemLocations = new List<ActionShuffleItems.ItemLocations>();

		// Token: 0x04009B07 RID: 39687
		[PublicizedFrom(EAccessModifier.Protected)]
		public static string PropItemLocation = "items_location";

		// Token: 0x02001A33 RID: 6707
		[PublicizedFrom(EAccessModifier.Protected)]
		public enum ItemLocations
		{
			// Token: 0x04009B09 RID: 39689
			Toolbelt,
			// Token: 0x04009B0A RID: 39690
			Backpack
		}
	}
}
