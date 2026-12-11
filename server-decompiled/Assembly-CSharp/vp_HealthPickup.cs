using System;
using UnityEngine;

// Token: 0x0200161D RID: 5661
public class vp_HealthPickup : vp_Pickup
{
	// Token: 0x0600B027 RID: 45095 RVA: 0x0041C4C8 File Offset: 0x0041A6C8
	[PublicizedFrom(EAccessModifier.Protected)]
	public override bool TryGive(vp_FPPlayerEventHandler player)
	{
		if (player.Health.Get() < 0f)
		{
			return false;
		}
		if (player.Health.Get() >= player.MaxHealth.Get())
		{
			return false;
		}
		player.Health.Set(Mathf.Min(player.MaxHealth.Get(), player.Health.Get() + this.Health));
		return true;
	}

	// Token: 0x04008377 RID: 33655
	public float Health = 1f;
}
