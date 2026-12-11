using System;
using System.Text;

namespace Platform
{
	// Token: 0x02001BF2 RID: 7154
	// (Invoke) Token: 0x0600D584 RID: 54660
	public delegate void PlatformMemoryRenderDelta<in T>(StringBuilder builder, T current, T last);
}
