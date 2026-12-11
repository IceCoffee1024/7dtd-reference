using System;
using UnityEngine;

// Token: 0x0200164B RID: 5707
public class vp_WeaponReloader : MonoBehaviour
{
	// Token: 0x0600B2DF RID: 45791 RVA: 0x0042DA3C File Offset: 0x0042BC3C
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void Awake()
	{
		this.m_Audio = base.GetComponent<AudioSource>();
		this.m_Player = (vp_PlayerEventHandler)base.transform.root.GetComponentInChildren(typeof(vp_PlayerEventHandler));
	}

	// Token: 0x0600B2E0 RID: 45792 RVA: 0x0042DA6F File Offset: 0x0042BC6F
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void Start()
	{
		this.m_Weapon = base.transform.GetComponent<vp_Weapon>();
	}

	// Token: 0x0600B2E1 RID: 45793 RVA: 0x0042DA82 File Offset: 0x0042BC82
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void OnEnable()
	{
		if (this.m_Player != null)
		{
			this.m_Player.Register(this);
		}
	}

	// Token: 0x0600B2E2 RID: 45794 RVA: 0x0042DA9E File Offset: 0x0042BC9E
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void OnDisable()
	{
		if (this.m_Player != null)
		{
			this.m_Player.Unregister(this);
		}
	}

	// Token: 0x0600B2E3 RID: 45795 RVA: 0x0042DABC File Offset: 0x0042BCBC
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual bool CanStart_Reload()
	{
		return this.m_Player.CurrentWeaponWielded.Get() && (this.m_Player.CurrentWeaponMaxAmmoCount.Get() == 0 || this.m_Player.CurrentWeaponAmmoCount.Get() != this.m_Player.CurrentWeaponMaxAmmoCount.Get()) && this.m_Player.CurrentWeaponClipCount.Get() >= 1;
	}

	// Token: 0x0600B2E4 RID: 45796 RVA: 0x0042DB44 File Offset: 0x0042BD44
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void OnStart_Reload()
	{
		this.m_Player.Reload.AutoDuration = this.m_Player.CurrentWeaponReloadDuration.Get();
		if (this.m_Audio != null)
		{
			this.m_Audio.pitch = Time.timeScale;
			this.m_Audio.PlayOneShot(this.SoundReload);
		}
	}

	// Token: 0x0600B2E5 RID: 45797 RVA: 0x0042DBA5 File Offset: 0x0042BDA5
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void OnStop_Reload()
	{
		this.m_Player.RefillCurrentWeapon.Try();
	}

	// Token: 0x17001524 RID: 5412
	// (get) Token: 0x0600B2E6 RID: 45798 RVA: 0x0042DBBD File Offset: 0x0042BDBD
	public virtual float OnValue_CurrentWeaponReloadDuration
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return this.ReloadDuration;
		}
	}

	// Token: 0x04008645 RID: 34373
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public vp_Weapon m_Weapon;

	// Token: 0x04008646 RID: 34374
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public vp_PlayerEventHandler m_Player;

	// Token: 0x04008647 RID: 34375
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public AudioSource m_Audio;

	// Token: 0x04008648 RID: 34376
	public AudioClip SoundReload;

	// Token: 0x04008649 RID: 34377
	public float ReloadDuration = 1f;
}
