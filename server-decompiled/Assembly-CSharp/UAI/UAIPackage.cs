using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

namespace UAI
{
	// Token: 0x020017F8 RID: 6136
	[Preserve]
	public class UAIPackage
	{
		// Token: 0x170017A2 RID: 6050
		// (get) Token: 0x0600BD68 RID: 48488 RVA: 0x004622F7 File Offset: 0x004604F7
		// (set) Token: 0x0600BD69 RID: 48489 RVA: 0x004622FF File Offset: 0x004604FF
		public string Name
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		// Token: 0x170017A3 RID: 6051
		// (get) Token: 0x0600BD6A RID: 48490 RVA: 0x00462308 File Offset: 0x00460508
		// (set) Token: 0x0600BD6B RID: 48491 RVA: 0x00462310 File Offset: 0x00460510
		public float Weight
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		// Token: 0x0600BD6C RID: 48492 RVA: 0x00462319 File Offset: 0x00460519
		public UAIPackage(string _name = "", float _weight = 1f)
		{
			this.Name = _name;
			this.Weight = _weight;
			this.actionList = new List<UAIAction>();
		}

		// Token: 0x0600BD6D RID: 48493 RVA: 0x0046233C File Offset: 0x0046053C
		public float DecideAction(Context _context, out UAIAction _chosenAction, out object _chosenTarget)
		{
			float num = 0f;
			_chosenAction = null;
			_chosenTarget = null;
			for (int i = 0; i < this.actionList.Count; i++)
			{
				int num2 = 0;
				int num3 = 0;
				while (num3 < _context.ConsiderationData.EntityTargets.Count && num2 <= UAIBase.MaxEntitiesToConsider)
				{
					float score = this.actionList[i].GetScore(_context, _context.ConsiderationData.EntityTargets[num3], 0f);
					if (score > num)
					{
						num = score;
						_chosenAction = this.actionList[i];
						_chosenTarget = _context.ConsiderationData.EntityTargets[num3];
					}
					num2++;
					num3++;
				}
				int num4 = 0;
				while (num4 < _context.ConsiderationData.WaypointTargets.Count && num4 <= UAIBase.MaxWaypointsToConsider)
				{
					float score2 = this.actionList[i].GetScore(_context, _context.ConsiderationData.WaypointTargets[num4], 0f);
					if (score2 > num)
					{
						num = score2;
						_chosenAction = this.actionList[i];
						_chosenTarget = _context.ConsiderationData.WaypointTargets[num4];
					}
					num4++;
				}
			}
			return num;
		}

		// Token: 0x0600BD6E RID: 48494 RVA: 0x00462478 File Offset: 0x00460678
		public List<UAIAction> GetActions()
		{
			return this.actionList;
		}

		// Token: 0x0600BD6F RID: 48495 RVA: 0x00462480 File Offset: 0x00460680
		public void AddAction(UAIAction _action)
		{
			this.actionList.Add(_action);
		}

		// Token: 0x04008DF1 RID: 36337
		[PublicizedFrom(EAccessModifier.Private)]
		public List<UAIAction> actionList;
	}
}
