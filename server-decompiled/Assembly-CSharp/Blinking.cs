using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000613 RID: 1555
[Preserve]
public class Blinking : LightState
{
	// Token: 0x17000549 RID: 1353
	// (get) Token: 0x060032CD RID: 13005 RVA: 0x0014A54C File Offset: 0x0014874C
	public override float LODThreshold
	{
		get
		{
			return 0.75f;
		}
	}

	// Token: 0x1700054A RID: 1354
	// (get) Token: 0x060032CE RID: 13006 RVA: 0x0014A553 File Offset: 0x00148753
	public override bool CanBeOn
	{
		get
		{
			return this.switchedOn;
		}
	}

	// Token: 0x1700054B RID: 1355
	// (get) Token: 0x060032CF RID: 13007 RVA: 0x0014A55B File Offset: 0x0014875B
	public override float Emissive
	{
		get
		{
			if (!this.switchedOn)
			{
				return 0f;
			}
			return 1f;
		}
	}

	// Token: 0x060032D0 RID: 13008 RVA: 0x0014A570 File Offset: 0x00148770
	[PublicizedFrom(EAccessModifier.Private)]
	public IEnumerator blink()
	{
		for (;;)
		{
			this.switchedOn = !this.switchedOn;
			yield return new WaitForSeconds(1f / this.lightLOD.StateRate);
		}
		yield break;
	}

	// Token: 0x060032D1 RID: 13009 RVA: 0x0014A57F File Offset: 0x0014877F
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnEnable()
	{
		base.StartCoroutine(this.blink());
	}

	// Token: 0x060032D2 RID: 13010 RVA: 0x0014A58E File Offset: 0x0014878E
	[PublicizedFrom(EAccessModifier.Private)]
	public void OnDisable()
	{
		base.StopAllCoroutines();
	}

	// Token: 0x04002823 RID: 10275
	[PublicizedFrom(EAccessModifier.Private)]
	[NonSerialized]
	public bool switchedOn = true;
}
