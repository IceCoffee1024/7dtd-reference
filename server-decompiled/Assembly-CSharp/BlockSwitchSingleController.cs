using System;
using UnityEngine;

// Token: 0x020000EF RID: 239
public class BlockSwitchSingleController : MonoBehaviour
{
	// Token: 0x17000066 RID: 102
	// (get) Token: 0x0600061A RID: 1562 RVA: 0x0002B7CF File Offset: 0x000299CF
	// (set) Token: 0x0600061B RID: 1563 RVA: 0x0002B7D7 File Offset: 0x000299D7
	public bool Activated
	{
		get
		{
			return this.activated;
		}
		set
		{
			this.activated = value;
			this.SetState();
		}
	}

	// Token: 0x0600061C RID: 1564 RVA: 0x0002B7E6 File Offset: 0x000299E6
	[PublicizedFrom(EAccessModifier.Private)]
	public void Start()
	{
		this.SetState();
	}

	// Token: 0x0600061D RID: 1565 RVA: 0x0002B7D7 File Offset: 0x000299D7
	public void SetState(bool _activated)
	{
		this.activated = _activated;
		this.SetState();
	}

	// Token: 0x0600061E RID: 1566 RVA: 0x0002B7EE File Offset: 0x000299EE
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void SetState()
	{
		if (this.ItemPrefab != null)
		{
			this.ItemPrefab.SetActive(!this.activated);
		}
	}

	// Token: 0x040006C9 RID: 1737
	public GameObject ItemPrefab;

	// Token: 0x040006CA RID: 1738
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public bool activated;
}
