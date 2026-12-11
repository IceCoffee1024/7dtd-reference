using System;
using System.Globalization;
using UnityEngine.Scripting;

namespace UAI
{
	// Token: 0x020017EF RID: 6127
	[Preserve]
	public class UAITaskWander : UAITaskBase
	{
		// Token: 0x0600BD46 RID: 48454 RVA: 0x00461B7C File Offset: 0x0045FD7C
		[PublicizedFrom(EAccessModifier.Protected)]
		public override void initializeParameters()
		{
			base.initializeParameters();
			if (this.Parameters.ContainsKey("max_distance"))
			{
				this.maxWanderDistance = StringParsers.ParseFloat(this.Parameters["max_distance"], 0, -1, NumberStyles.Any);
			}
		}

		// Token: 0x0600BD47 RID: 48455 RVA: 0x00461BB8 File Offset: 0x0045FDB8
		public override void Start(Context _context)
		{
			base.Start(_context);
			int num = 10;
			_context.Self.FindPath(RandomPositionGenerator.CalcAround(_context.Self, num, num), _context.Self.GetMoveSpeed(), false, null);
		}

		// Token: 0x0600BD48 RID: 48456 RVA: 0x00461B5A File Offset: 0x0045FD5A
		public override void Update(Context _context)
		{
			base.Update(_context);
			if (_context.Self.getNavigator().noPathAndNotPlanningOne())
			{
				this.Stop(_context);
			}
		}

		// Token: 0x04008DD3 RID: 36307
		public float maxWanderDistance;
	}
}
