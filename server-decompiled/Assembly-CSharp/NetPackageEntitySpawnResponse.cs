using System;
using UnityEngine.Scripting;

// Token: 0x020007F8 RID: 2040
[Preserve]
public class NetPackageEntitySpawnResponse : NetPackage
{
	// Token: 0x06003C28 RID: 15400 RVA: 0x0018237A File Offset: 0x0018057A
	public NetPackageEntitySpawnResponse Setup(bool _success, ItemValue _itemValue)
	{
		this.success = _success;
		this.itemValue = _itemValue;
		return this;
	}

	// Token: 0x06003C29 RID: 15401 RVA: 0x0018238B File Offset: 0x0018058B
	public override void read(PooledBinaryReader _reader)
	{
		this.success = _reader.ReadBoolean();
		this.itemValue = new ItemValue();
		this.itemValue.Read(_reader);
	}

	// Token: 0x06003C2A RID: 15402 RVA: 0x001823B0 File Offset: 0x001805B0
	public override void write(PooledBinaryWriter _writer)
	{
		base.write(_writer);
		_writer.Write(this.success);
		this.itemValue.Write(_writer);
	}

	// Token: 0x06003C2B RID: 15403 RVA: 0x001823D4 File Offset: 0x001805D4
	public override void ProcessPackage(World _world, GameManager _callbacks)
	{
		EntityPlayerLocal primaryPlayer = _world.GetPrimaryPlayer();
		bool flag = this.itemValue.ItemClass.HasAnyTags(FastTags<TagGroup.Global>.Parse("vehicle"));
		bool flag2 = this.itemValue.ItemClass.HasAnyTags(FastTags<TagGroup.Global>.Parse("drone"));
		bool flag3 = this.itemValue.ItemClass.HasAnyTags(FastTags<TagGroup.Global>.Parse("turretRanged")) || this.itemValue.ItemClass.HasAnyTags(FastTags<TagGroup.Global>.Parse("turretMelee"));
		if (this.success)
		{
			if (flag)
			{
				if (primaryPlayer.inventory.holdingItem.Equals(this.itemValue.ItemClass))
				{
					ItemActionSpawnVehicle itemActionSpawnVehicle = primaryPlayer.inventory.holdingItem.Actions[1] as ItemActionSpawnVehicle;
					if (itemActionSpawnVehicle != null)
					{
						itemActionSpawnVehicle.ClearPreview(primaryPlayer.inventory.holdingItemData.actionData[1]);
					}
				}
				primaryPlayer.inventory.DecItem(this.itemValue, 1, false, null);
				primaryPlayer.PlayOneShot("placeblock", false, false, false, null, 1f);
				return;
			}
			if (primaryPlayer.inventory.holdingItem.Equals(this.itemValue.ItemClass))
			{
				ItemActionSpawnTurret itemActionSpawnTurret = primaryPlayer.inventory.holdingItem.Actions[1] as ItemActionSpawnTurret;
				if (itemActionSpawnTurret != null)
				{
					itemActionSpawnTurret.ClearPreview(primaryPlayer.inventory.holdingItemData.actionData[1]);
				}
			}
			primaryPlayer.inventory.DecItem(this.itemValue, 1, false, null);
			primaryPlayer.PlayOneShot("placeblock", false, false, false, null, 1f);
			return;
		}
		else
		{
			if (flag)
			{
				GameManager.ShowTooltip(primaryPlayer, "uiCannotAddVehicle", false, false, 0f);
				return;
			}
			if (flag2)
			{
				GameManager.ShowTooltip(primaryPlayer, "uiCannotAddDrone", false, false, 0f);
				return;
			}
			if (flag3)
			{
				GameManager.ShowTooltip(primaryPlayer, "uiCannotAddTurret", false, false, 0f);
			}
			return;
		}
	}

	// Token: 0x040030E1 RID: 12513
	public bool success;

	// Token: 0x040030E2 RID: 12514
	public ItemValue itemValue;
}
