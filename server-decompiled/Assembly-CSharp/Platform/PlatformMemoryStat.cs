using System;
using System.Collections.Generic;
using System.Text;

namespace Platform
{
	// Token: 0x02001BFB RID: 7163
	public sealed class PlatformMemoryStat<T> : IPlatformMemoryStat<T>, IPlatformMemoryStat
	{
		// Token: 0x0600D5A8 RID: 54696 RVA: 0x004D280F File Offset: 0x004D0A0F
		[PublicizedFrom(EAccessModifier.Private)]
		public PlatformMemoryStat(string name)
		{
			this.m_columnValues = new EnumDictionary<MemoryStatColumn, T>();
			this.m_columnLastValues = new EnumDictionary<MemoryStatColumn, T>();
			this.Name = name;
		}

		// Token: 0x17001B15 RID: 6933
		// (get) Token: 0x0600D5A9 RID: 54697 RVA: 0x004D2834 File Offset: 0x004D0A34
		public string Name { get; }

		// Token: 0x0600D5AA RID: 54698 RVA: 0x004D283C File Offset: 0x004D0A3C
		public void UpdateLast()
		{
			foreach (KeyValuePair<MemoryStatColumn, T> keyValuePair in this.m_columnValues)
			{
				MemoryStatColumn memoryStatColumn;
				T t;
				keyValuePair.Deconstruct(out memoryStatColumn, out t);
				MemoryStatColumn memoryStatColumn2 = memoryStatColumn;
				T t2 = t;
				this.m_columnLastValues[memoryStatColumn2] = t2;
			}
		}

		// Token: 0x0600D5AB RID: 54699 RVA: 0x004D28A8 File Offset: 0x004D0AA8
		public void RenderColumn(StringBuilder builder, MemoryStatColumn column, bool delta)
		{
			T t;
			if (!this.m_columnValues.TryGetValue(column, out t))
			{
				return;
			}
			if (!delta)
			{
				PlatformMemoryRenderValue<T> renderValue = this.RenderValue;
				if (renderValue == null)
				{
					return;
				}
				renderValue(builder, t);
				return;
			}
			else
			{
				T t2 = this.m_columnLastValues[column];
				PlatformMemoryRenderDelta<T> renderDelta = this.RenderDelta;
				if (renderDelta == null)
				{
					return;
				}
				renderDelta(builder, t, t2);
				return;
			}
		}

		// Token: 0x14000123 RID: 291
		// (add) Token: 0x0600D5AC RID: 54700 RVA: 0x004D28FC File Offset: 0x004D0AFC
		// (remove) Token: 0x0600D5AD RID: 54701 RVA: 0x004D2934 File Offset: 0x004D0B34
		public event PlatformMemoryColumnChangedHandler<T> ColumnSetAfter;

		// Token: 0x17001B16 RID: 6934
		// (get) Token: 0x0600D5AE RID: 54702 RVA: 0x004D2969 File Offset: 0x004D0B69
		// (set) Token: 0x0600D5AF RID: 54703 RVA: 0x004D2971 File Offset: 0x004D0B71
		public PlatformMemoryRenderValue<T> RenderValue { get; set; }

		// Token: 0x17001B17 RID: 6935
		// (get) Token: 0x0600D5B0 RID: 54704 RVA: 0x004D297A File Offset: 0x004D0B7A
		// (set) Token: 0x0600D5B1 RID: 54705 RVA: 0x004D2982 File Offset: 0x004D0B82
		public PlatformMemoryRenderDelta<T> RenderDelta { get; set; }

		// Token: 0x0600D5B2 RID: 54706 RVA: 0x004D298B File Offset: 0x004D0B8B
		public void Set(MemoryStatColumn column, T value)
		{
			this.m_columnValues[column] = value;
			if (!this.m_columnLastValues.ContainsKey(column))
			{
				this.m_columnLastValues[column] = value;
			}
			PlatformMemoryColumnChangedHandler<T> columnSetAfter = this.ColumnSetAfter;
			if (columnSetAfter == null)
			{
				return;
			}
			columnSetAfter(column, value);
		}

		// Token: 0x0600D5B3 RID: 54707 RVA: 0x004D29C7 File Offset: 0x004D0BC7
		public bool TryGet(MemoryStatColumn column, out T value)
		{
			return this.m_columnValues.TryGetValue(column, out value);
		}

		// Token: 0x0600D5B4 RID: 54708 RVA: 0x004D29D6 File Offset: 0x004D0BD6
		public bool TryGetLast(MemoryStatColumn column, out T value)
		{
			return this.m_columnLastValues.TryGetValue(column, out value);
		}

		// Token: 0x0600D5B5 RID: 54709 RVA: 0x004D29E5 File Offset: 0x004D0BE5
		public static IPlatformMemoryStat<T> Create(string name)
		{
			return new PlatformMemoryStat<T>(name);
		}

		// Token: 0x0400A2E9 RID: 41705
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly EnumDictionary<MemoryStatColumn, T> m_columnValues;

		// Token: 0x0400A2EA RID: 41706
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly EnumDictionary<MemoryStatColumn, T> m_columnLastValues;
	}
}
