using System;
using UnityEngine;

// Token: 0x02000617 RID: 1559
public abstract class LightState : MonoBehaviour
{
	// Token: 0x17000551 RID: 1361
	// (get) Token: 0x060032E4 RID: 13028 RVA: 0x00040FBC File Offset: 0x0003F1BC
	public virtual float LODThreshold
	{
		get
		{
			return 1f;
		}
	}

	// Token: 0x17000552 RID: 1362
	// (get) Token: 0x060032E5 RID: 13029 RVA: 0x0001FF61 File Offset: 0x0001E161
	public virtual bool CanBeOn
	{
		get
		{
			return true;
		}
	}

	// Token: 0x17000553 RID: 1363
	// (get) Token: 0x060032E6 RID: 13030 RVA: 0x00040FBC File Offset: 0x0003F1BC
	public virtual float Intensity
	{
		get
		{
			return 1f;
		}
	}

	// Token: 0x17000554 RID: 1364
	// (get) Token: 0x060032E7 RID: 13031 RVA: 0x00040FBC File Offset: 0x0003F1BC
	public virtual float Emissive
	{
		get
		{
			return 1f;
		}
	}

	// Token: 0x17000555 RID: 1365
	// (get) Token: 0x060032E8 RID: 13032 RVA: 0x0014A989 File Offset: 0x00148B89
	public virtual float AudioFrequency
	{
		get
		{
			if (!this.lightLOD)
			{
				return -1f;
			}
			return this.lightLOD.StateRate;
		}
	}

	// Token: 0x060032E9 RID: 13033 RVA: 0x0014A9A9 File Offset: 0x00148BA9
	[PublicizedFrom(EAccessModifier.Protected)]
	public virtual void Awake()
	{
		this.lightLOD = base.gameObject.GetComponent<LightLOD>();
	}

	// Token: 0x060032EA RID: 13034 RVA: 0x0014A9BC File Offset: 0x00148BBC
	public virtual void Kill()
	{
		global::UnityEngine.Object.Destroy(this);
	}

	// Token: 0x060032EB RID: 13035 RVA: 0x00002C47 File Offset: 0x00000E47
	[PublicizedFrom(EAccessModifier.Protected)]
	public LightState()
	{
	}

	// Token: 0x0400283D RID: 10301
	[PublicizedFrom(EAccessModifier.Protected)]
	[NonSerialized]
	public LightLOD lightLOD;
}
