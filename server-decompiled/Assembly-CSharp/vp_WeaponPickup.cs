using System;

// Token: 0x02001622 RID: 5666
public class vp_WeaponPickup : vp_Pickup
{
	// Token: 0x0600B03A RID: 45114 RVA: 0x0041CE08 File Offset: 0x0041B008
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool TryGive(vp_FPPlayerEventHandler player)
	{
		if (player.Dead.Active)
		{
			return false;
		}
		if (!base.TryGive(player))
		{
			return false;
		}
		player.SetWeaponByName.Try(this.InventoryName);
		if (this.AmmoIncluded > 0)
		{
			player.AddAmmo.Try(new object[] { this.InventoryName, this.AmmoIncluded });
		}
		return true;
	}

	// Token: 0x0400839A RID: 33690
	public int AmmoIncluded;
}
