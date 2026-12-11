using System;
using UnityEngine.Scripting;

namespace UAI
{
	// Token: 0x020017F7 RID: 6135
	[Preserve]
	public struct ActionData
	{
		// Token: 0x170017A1 RID: 6049
		// (get) Token: 0x0600BD66 RID: 48486 RVA: 0x00462268 File Offset: 0x00460468
		public UAITaskBase CurrentTask
		{
			get
			{
				if (this.Action == null || this.Action.GetTasks() == null || this.TaskIndex < 0 || this.TaskIndex >= this.Action.GetTasks().Count)
				{
					return null;
				}
				return this.Action.GetTasks()[this.TaskIndex];
			}
		}

		// Token: 0x0600BD67 RID: 48487 RVA: 0x004622C3 File Offset: 0x004604C3
		public void ClearData()
		{
			this.Data = null;
			this.TaskStartTimeStamp = 0UL;
			this.Initialized = false;
			this.Started = false;
			this.Executing = false;
			this.Failed = false;
			this.Finished = false;
		}

		// Token: 0x04008DE5 RID: 36325
		public UAIAction Action;

		// Token: 0x04008DE6 RID: 36326
		public object Target;

		// Token: 0x04008DE7 RID: 36327
		public object Data;

		// Token: 0x04008DE8 RID: 36328
		public int TaskIndex;

		// Token: 0x04008DE9 RID: 36329
		public ulong TaskStartTimeStamp;

		// Token: 0x04008DEA RID: 36330
		public bool Initialized;

		// Token: 0x04008DEB RID: 36331
		public bool Started;

		// Token: 0x04008DEC RID: 36332
		public bool Executing;

		// Token: 0x04008DED RID: 36333
		public bool Failed;

		// Token: 0x04008DEE RID: 36334
		public bool Finished;
	}
}
