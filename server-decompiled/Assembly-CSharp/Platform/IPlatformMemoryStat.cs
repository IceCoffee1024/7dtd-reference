using System;
using System.Text;

namespace Platform
{
	// Token: 0x02001BEF RID: 7151
	public interface IPlatformMemoryStat
	{
		// Token: 0x17001B12 RID: 6930
		// (get) Token: 0x0600D578 RID: 54648
		string Name { get; }

		// Token: 0x0600D579 RID: 54649
		void RenderColumn(StringBuilder builder, MemoryStatColumn column, bool delta);

		// Token: 0x0600D57A RID: 54650
		void UpdateLast();
	}
}
