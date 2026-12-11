using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

namespace UAI
{
	// Token: 0x020017F0 RID: 6128
	[Preserve]
	public class UAIAction
	{
		// Token: 0x1700179E RID: 6046
		// (get) Token: 0x0600BD4A RID: 48458 RVA: 0x00461BF4 File Offset: 0x0045FDF4
		// (set) Token: 0x0600BD4B RID: 48459 RVA: 0x00461BFC File Offset: 0x0045FDFC
		public string Name
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		// Token: 0x1700179F RID: 6047
		// (get) Token: 0x0600BD4C RID: 48460 RVA: 0x00461C05 File Offset: 0x0045FE05
		// (set) Token: 0x0600BD4D RID: 48461 RVA: 0x00461C0D File Offset: 0x0045FE0D
		public float Weight
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		// Token: 0x0600BD4E RID: 48462 RVA: 0x00461C16 File Offset: 0x0045FE16
		public UAIAction(string _name, float _weight)
		{
			this.Name = _name;
			this.Weight = _weight;
			this.considerations = new List<UAIConsiderationBase>();
			this.tasks = new List<UAITaskBase>();
		}

		// Token: 0x0600BD4F RID: 48463 RVA: 0x00461C44 File Offset: 0x0045FE44
		public float GetScore(Context _context, object _target, float min = 0f)
		{
			float num = 1f;
			if (this.considerations.Count == 0)
			{
				return num * this.Weight;
			}
			if (this.tasks.Count == 0)
			{
				return 0f;
			}
			for (int i = 0; i < this.considerations.Count; i++)
			{
				if (0f > num || num < min)
				{
					return 0f;
				}
				num *= this.considerations[i].ComputeResponseCurve(this.considerations[i].GetScore(_context, _target));
			}
			return (num + (1f - num) * (float)(1 - 1 / this.considerations.Count) * num) * this.Weight;
		}

		// Token: 0x0600BD50 RID: 48464 RVA: 0x00461CF2 File Offset: 0x0045FEF2
		public void AddConsideration(UAIConsiderationBase _c)
		{
			this.considerations.Add(_c);
		}

		// Token: 0x0600BD51 RID: 48465 RVA: 0x00461D00 File Offset: 0x0045FF00
		public void AddTask(UAITaskBase _t)
		{
			this.tasks.Add(_t);
		}

		// Token: 0x0600BD52 RID: 48466 RVA: 0x00461D0E File Offset: 0x0045FF0E
		public List<UAIConsiderationBase> GetConsiderations()
		{
			return this.considerations;
		}

		// Token: 0x0600BD53 RID: 48467 RVA: 0x00461D16 File Offset: 0x0045FF16
		public List<UAITaskBase> GetTasks()
		{
			return this.tasks;
		}

		// Token: 0x04008DD6 RID: 36310
		[PublicizedFrom(EAccessModifier.Private)]
		public List<UAITaskBase> tasks;

		// Token: 0x04008DD7 RID: 36311
		[PublicizedFrom(EAccessModifier.Private)]
		public List<UAIConsiderationBase> considerations;
	}
}
