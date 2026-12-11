using System;
using System.Collections.Generic;
using UnityEngine.Scripting;

namespace UAI
{
	// Token: 0x020017EC RID: 6124
	[Preserve]
	public class UAITaskBase
	{
		// Token: 0x1700179D RID: 6045
		// (get) Token: 0x0600BD35 RID: 48437 RVA: 0x00461804 File Offset: 0x0045FA04
		// (set) Token: 0x0600BD36 RID: 48438 RVA: 0x0046180C File Offset: 0x0045FA0C
		public string Name { get; set; }

		// Token: 0x0600BD37 RID: 48439 RVA: 0x00461815 File Offset: 0x0045FA15
		public virtual void Init(Context _context)
		{
			_context.ActionData.Initialized = true;
			_context.ActionData.Started = false;
			_context.ActionData.Executing = false;
			if (!this.parmsInitialized)
			{
				this.initializeParameters();
				this.parmsInitialized = true;
			}
		}

		// Token: 0x0600BD38 RID: 48440 RVA: 0x000027FC File Offset: 0x000009FC
		[PublicizedFrom(EAccessModifier.Protected)]
		public virtual void initializeParameters()
		{
		}

		// Token: 0x0600BD39 RID: 48441 RVA: 0x00461850 File Offset: 0x0045FA50
		public virtual void Start(Context _context)
		{
			_context.ActionData.Started = true;
			_context.ActionData.Executing = true;
		}

		// Token: 0x0600BD3A RID: 48442 RVA: 0x000027FC File Offset: 0x000009FC
		public virtual void Update(Context _context)
		{
		}

		// Token: 0x0600BD3B RID: 48443 RVA: 0x0046186A File Offset: 0x0045FA6A
		public virtual void Stop(Context _context)
		{
			_context.ActionData.Executing = false;
		}

		// Token: 0x0600BD3C RID: 48444 RVA: 0x00461878 File Offset: 0x0045FA78
		public virtual void Reset(Context _context)
		{
			_context.ActionData.ClearData();
		}

		// Token: 0x04008DCD RID: 36301
		public Dictionary<string, string> Parameters = new Dictionary<string, string>();

		// Token: 0x04008DCE RID: 36302
		[PublicizedFrom(EAccessModifier.Private)]
		public bool parmsInitialized;
	}
}
