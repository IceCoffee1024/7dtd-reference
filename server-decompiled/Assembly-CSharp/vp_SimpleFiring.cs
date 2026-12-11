using System;
using UnityEngine;

// Token: 0x02001645 RID: 5701
public class vp_SimpleFiring : MonoBehaviour
{
	// Token: 0x0600B296 RID: 45718 RVA: 0x0042C7FD File Offset: 0x0042A9FD
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void Awake()
	{
		this.m_Player = (vp_PlayerEventHandler)base.transform.root.GetComponentInChildren(typeof(vp_PlayerEventHandler));
	}

	// Token: 0x0600B297 RID: 45719 RVA: 0x0042C824 File Offset: 0x0042AA24
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void OnEnable()
	{
		if (this.m_Player != null)
		{
			this.m_Player.Register(this);
		}
	}

	// Token: 0x0600B298 RID: 45720 RVA: 0x0042C840 File Offset: 0x0042AA40
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void OnDisable()
	{
		if (this.m_Player != null)
		{
			this.m_Player.Unregister(this);
		}
	}

	// Token: 0x0600B299 RID: 45721 RVA: 0x0042C85C File Offset: 0x0042AA5C
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void Update()
	{
		if (this.m_Player.Attack.Active)
		{
			this.m_Player.Fire.Try();
		}
	}

	// Token: 0x04008618 RID: 34328
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public vp_PlayerEventHandler m_Player;
}
