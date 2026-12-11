using System;
using UnityEngine;

// Token: 0x02001652 RID: 5714
public class vp_SimpleCrosshair : MonoBehaviour
{
	// Token: 0x0600B322 RID: 45858 RVA: 0x0042EDC7 File Offset: 0x0042CFC7
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void Awake()
	{
		this.m_Player = global::UnityEngine.Object.FindAnyObjectByType<vp_FPPlayerEventHandler>();
	}

	// Token: 0x0600B323 RID: 45859 RVA: 0x0042EDD4 File Offset: 0x0042CFD4
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void OnEnable()
	{
		if (this.m_Player != null)
		{
			this.m_Player.Register(this);
		}
	}

	// Token: 0x0600B324 RID: 45860 RVA: 0x0042EDF0 File Offset: 0x0042CFF0
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void OnDisable()
	{
		if (this.m_Player != null)
		{
			this.m_Player.Unregister(this);
		}
	}

	// Token: 0x0600B325 RID: 45861 RVA: 0x0042EE0C File Offset: 0x0042D00C
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnGUI()
	{
		if (this.m_ImageCrosshair == null)
		{
			return;
		}
		if (this.HideOnFirstPersonZoom && this.m_Player.Zoom.Active && this.m_Player.IsFirstPerson.Get())
		{
			return;
		}
		if (this.HideOnDeath && this.m_Player.Dead.Active)
		{
			return;
		}
		GUI.color = new Color(1f, 1f, 1f, 0.8f);
		GUI.DrawTexture(new Rect((float)Screen.width * 0.5f - (float)this.m_ImageCrosshair.width * 0.5f, (float)Screen.height * 0.5f - (float)this.m_ImageCrosshair.height * 0.5f, (float)this.m_ImageCrosshair.width, (float)this.m_ImageCrosshair.height), this.m_ImageCrosshair);
		GUI.color = Color.white;
	}

	// Token: 0x17001532 RID: 5426
	// (get) Token: 0x0600B326 RID: 45862 RVA: 0x0042EF03 File Offset: 0x0042D103
	// (set) Token: 0x0600B327 RID: 45863 RVA: 0x0042EF0B File Offset: 0x0042D10B
	public virtual Texture OnValue_Crosshair
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			return this.m_ImageCrosshair;
		}
		[PublicizedFrom(EAccessModifier.Protected)]
		set
		{
			this.m_ImageCrosshair = value;
		}
	}

	// Token: 0x0400867B RID: 34427
	public Texture m_ImageCrosshair;

	// Token: 0x0400867C RID: 34428
	public bool HideOnFirstPersonZoom = true;

	// Token: 0x0400867D RID: 34429
	public bool HideOnDeath = true;

	// Token: 0x0400867E RID: 34430
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public vp_FPPlayerEventHandler m_Player;
}
