using System;

// Token: 0x02001637 RID: 5687
public class vp_FPWeaponHandler : vp_WeaponHandler
{
	// Token: 0x0600B1D3 RID: 45523 RVA: 0x00427A23 File Offset: 0x00425C23
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual bool OnAttempt_AutoReload()
	{
		return this.ReloadAutomatically && this.m_Player.Reload.TryStart(true);
	}
}
