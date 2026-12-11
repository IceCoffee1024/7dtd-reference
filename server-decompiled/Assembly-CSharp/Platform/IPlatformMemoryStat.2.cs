using System;

namespace Platform
{
	// Token: 0x02001BF3 RID: 7155
	public interface IPlatformMemoryStat<T> : IPlatformMemoryStat
	{
		// Token: 0x14000122 RID: 290
		// (add) Token: 0x0600D587 RID: 54663
		// (remove) Token: 0x0600D588 RID: 54664
		event PlatformMemoryColumnChangedHandler<T> ColumnSetAfter;

		// Token: 0x17001B13 RID: 6931
		// (get) Token: 0x0600D589 RID: 54665
		// (set) Token: 0x0600D58A RID: 54666
		PlatformMemoryRenderValue<T> RenderValue { get; set; }

		// Token: 0x17001B14 RID: 6932
		// (get) Token: 0x0600D58B RID: 54667
		// (set) Token: 0x0600D58C RID: 54668
		PlatformMemoryRenderDelta<T> RenderDelta { get; set; }

		// Token: 0x0600D58D RID: 54669
		void Set(MemoryStatColumn column, T value);

		// Token: 0x0600D58E RID: 54670
		bool TryGet(MemoryStatColumn column, out T value);

		// Token: 0x0600D58F RID: 54671
		bool TryGetLast(MemoryStatColumn column, out T value);
	}
}
