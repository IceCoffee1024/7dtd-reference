using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000455 RID: 1109
[Preserve]
public class EAIRunawayWhenHurt : EAIRunAway
{
	// Token: 0x060021C1 RID: 8641 RVA: 0x000CC4FD File Offset: 0x000CA6FD
	public EAIRunawayWhenHurt()
	{
		this.MutexBits = 1;
	}

	// Token: 0x060021C2 RID: 8642 RVA: 0x000CC518 File Offset: 0x000CA718
	public override void SetData(Dictionary<string, string> data)
	{
		base.SetData(data);
		string text;
		if (data.TryGetValue("runChance", out text))
		{
			this.lowHealthPercent = 0f;
			if (StringParsers.ParseFloat(text, 0, -1, NumberStyles.Any) >= base.RandomFloat)
			{
				base.GetData(data, "healthPer", ref this.lowHealthPercent);
				if (data.TryGetValue("healthPerMax", out text))
				{
					float num = StringParsers.ParseFloat(text, 0, -1, NumberStyles.Any);
					this.lowHealthPercent += base.RandomFloat * (num - this.lowHealthPercent);
				}
			}
		}
	}

	// Token: 0x060021C3 RID: 8643 RVA: 0x000CC5A8 File Offset: 0x000CA7A8
	public override bool CanExecute()
	{
		this.enemy = this.theEntity.GetRevengeTarget();
		return this.enemy && (this.lowHealthPercent >= 1f || (float)this.theEntity.Health / (float)this.theEntity.GetMaxHealth() < this.lowHealthPercent) && base.CanExecute();
	}

	// Token: 0x060021C4 RID: 8644 RVA: 0x000CC60B File Offset: 0x000CA80B
	public override bool Continue()
	{
		return base.Continue();
	}

	// Token: 0x060021C5 RID: 8645 RVA: 0x000CC613 File Offset: 0x000CA813
	public override void Update()
	{
		base.Update();
		this.theEntity.navigator.setMoveSpeed(this.theEntity.IsInWater() ? this.theEntity.GetMoveSpeed() : this.theEntity.GetMoveSpeedPanic());
	}

	// Token: 0x060021C6 RID: 8646 RVA: 0x000CC650 File Offset: 0x000CA850
	[PublicizedFrom(EAccessModifier.Protected)]
	public override Vector3 GetFleeFromPos()
	{
		if (this.enemy)
		{
			return this.enemy.position;
		}
		return this.theEntity.position;
	}

	// Token: 0x060021C7 RID: 8647 RVA: 0x000CC676 File Offset: 0x000CA876
	public override string ToString()
	{
		return string.Format("{0}, per {1}", base.ToString(), this.lowHealthPercent);
	}

	// Token: 0x0400175F RID: 5983
	[PublicizedFrom(EAccessModifier.Private)]
	public float lowHealthPercent = 1f;
}
