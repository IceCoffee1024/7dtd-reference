using System;
using UnityEngine;

// Token: 0x02001643 RID: 5699
public class vp_PlayerRespawner : vp_Respawner
{
	// Token: 0x1700150C RID: 5388
	// (get) Token: 0x0600B27B RID: 45691 RVA: 0x0042C051 File Offset: 0x0042A251
	public vp_PlayerEventHandler Player
	{
		[PublicizedFrom(EAccessModifier.Protected)]
		get
		{
			if (this.m_Player == null)
			{
				this.m_Player = base.transform.GetComponent<vp_PlayerEventHandler>();
			}
			return this.m_Player;
		}
	}

	// Token: 0x0600B27C RID: 45692 RVA: 0x0042C078 File Offset: 0x0042A278
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void Awake()
	{
		base.Awake();
	}

	// Token: 0x0600B27D RID: 45693 RVA: 0x0042C080 File Offset: 0x0042A280
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void OnEnable()
	{
		if (this.Player != null)
		{
			this.Player.Register(this);
		}
		base.OnEnable();
	}

	// Token: 0x0600B27E RID: 45694 RVA: 0x0042C0A2 File Offset: 0x0042A2A2
	[PublicizedFrom(EAccessModifier.Protected)]
	public override void OnDisable()
	{
		if (this.Player != null)
		{
			this.Player.Unregister(this);
		}
	}

	// Token: 0x0600B27F RID: 45695 RVA: 0x0042C0C0 File Offset: 0x0042A2C0
	public override void Reset()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		if (this.Player == null)
		{
			return;
		}
		this.Player.Position.Set(this.Placement.Position);
		this.Player.Rotation.Set(this.Placement.Rotation.eulerAngles);
		this.Player.Stop.Send();
	}

	// Token: 0x04008604 RID: 34308
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public vp_PlayerEventHandler m_Player;
}
