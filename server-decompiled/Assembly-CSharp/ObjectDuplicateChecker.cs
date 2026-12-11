using System;
using System.Collections.Generic;
using System.Text;

// Token: 0x02001489 RID: 5257
public class ObjectDuplicateChecker<T> where T : class, IEquatable<T>
{
	// Token: 0x0600A489 RID: 42121 RVA: 0x003DA4A4 File Offset: 0x003D86A4
	public void AddValue(T value)
	{
		int i = 0;
		while (i < this.Objects.Count)
		{
			if (this.Objects[i].Value == value)
			{
				if (this.Objects[i].Value == value)
				{
					this.Objects[i].SharedCount++;
					return;
				}
				this.Objects[i].DupeCount++;
				return;
			}
			else
			{
				i++;
			}
		}
		this.Objects.Add(new ObjectDuplicateChecker<T>.ObjectInfo
		{
			Value = value,
			DupeCount = 0,
			SharedCount = 1
		});
	}

	// Token: 0x0600A48A RID: 42122 RVA: 0x003DA560 File Offset: 0x003D8760
	public string GenerateReport()
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		StringBuilder stringBuilder = new StringBuilder();
		foreach (ObjectDuplicateChecker<T>.ObjectInfo objectInfo in this.Objects)
		{
			int sizeAuto = MemoryTracker.GetSizeAuto(objectInfo.Value);
			int num4 = sizeAuto + sizeAuto * objectInfo.DupeCount;
			num += num4;
			num2 += sizeAuto;
			num3 += sizeAuto * objectInfo.SharedCount;
		}
		stringBuilder.AppendLine(string.Format("    Size(in memory): {0:F2}kb, Size(est unduped): {1:F2}kb, Size(saved by sharing): {2:F2}kb", (double)num / 1024.0, (double)num2 / 1024.0, (double)num3 / 1024.0));
		return stringBuilder.ToString();
	}

	// Token: 0x04007B56 RID: 31574
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly List<ObjectDuplicateChecker<T>.ObjectInfo> Objects = new List<ObjectDuplicateChecker<T>.ObjectInfo>();

	// Token: 0x0200148A RID: 5258
	[PublicizedFrom(EAccessModifier.Private)]
	public class ObjectInfo
	{
		// Token: 0x04007B57 RID: 31575
		public T Value;

		// Token: 0x04007B58 RID: 31576
		public int DupeCount;

		// Token: 0x04007B59 RID: 31577
		public int SharedCount;
	}
}
