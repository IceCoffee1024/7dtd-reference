using System;
using UnityEngine.Scripting;

// Token: 0x0200041D RID: 1053
[Preserve]
public class AIDirectorPlayerState : IMemoryPoolableObject
{
	// Token: 0x0600206D RID: 8301 RVA: 0x000C461C File Offset: 0x000C281C
	public AIDirectorPlayerState Construct(EntityPlayer _player)
	{
		this.Player = _player;
		this.m_dead = false;
		return this;
	}

	// Token: 0x0600206E RID: 8302 RVA: 0x000C462D File Offset: 0x000C282D
	public void Reset()
	{
		this.Player = null;
	}

	// Token: 0x0600206F RID: 8303 RVA: 0x000027FC File Offset: 0x000009FC
	public void Cleanup()
	{
	}

	// Token: 0x170003B9 RID: 953
	// (get) Token: 0x06002070 RID: 8304 RVA: 0x000C4636 File Offset: 0x000C2836
	// (set) Token: 0x06002071 RID: 8305 RVA: 0x000C463E File Offset: 0x000C283E
	public AIDirectorPlayerInventory Inventory
	{
		get
		{
			return this.m_inventory;
		}
		set
		{
			this.m_inventory = value;
		}
	}

	// Token: 0x170003BA RID: 954
	// (get) Token: 0x06002072 RID: 8306 RVA: 0x000C4647 File Offset: 0x000C2847
	// (set) Token: 0x06002073 RID: 8307 RVA: 0x000C464F File Offset: 0x000C284F
	public bool Dead
	{
		get
		{
			return this.m_dead;
		}
		set
		{
			this.m_dead = value;
		}
	}

	// Token: 0x04001635 RID: 5685
	public const float kCheckUndergroundTime = 5f;

	// Token: 0x04001636 RID: 5686
	public const int kNumBlocksUnderground = 10;

	// Token: 0x04001637 RID: 5687
	public EntityPlayer Player;

	// Token: 0x04001638 RID: 5688
	[PublicizedFrom(EAccessModifier.Private)]
	public AIDirectorPlayerInventory m_inventory;

	// Token: 0x04001639 RID: 5689
	[PublicizedFrom(EAccessModifier.Private)]
	public bool m_dead;
}
