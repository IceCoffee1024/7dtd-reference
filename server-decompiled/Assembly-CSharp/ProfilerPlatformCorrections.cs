using System;
using System.Text;
using Unity.Profiling;

// Token: 0x02001565 RID: 5477
public static class ProfilerPlatformCorrections
{
	// Token: 0x0600AB72 RID: 43890 RVA: 0x00401085 File Offset: 0x003FF285
	public static IMetric Graphics(string header, string usedOrReserved)
	{
		return new ProfilerRecorderMetric
		{
			Header = header,
			recorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "Gfx " + usedOrReserved + " Memory", 1, ProfilerRecorderOptions.Default)
		};
	}

	// Token: 0x0600AB73 RID: 43891 RVA: 0x004010B6 File Offset: 0x003FF2B6
	public static IMetric Native(string header, string usedOrReserved)
	{
		return new ProfilerPlatformCorrections.NativeDefault(header, usedOrReserved);
	}

	// Token: 0x0600AB74 RID: 43892 RVA: 0x004010BF File Offset: 0x003FF2BF
	public static IMetric TotalTracked(string header, string usedOrReserved)
	{
		return new ProfilerRecorderMetric
		{
			Header = header,
			recorder = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "Total " + usedOrReserved + " Memory", 1, ProfilerRecorderOptions.Default)
		};
	}

	// Token: 0x02001566 RID: 5478
	public class NativeDefault : IMetric
	{
		// Token: 0x1700141D RID: 5149
		// (get) Token: 0x0600AB75 RID: 43893 RVA: 0x004010F0 File Offset: 0x003FF2F0
		// (set) Token: 0x0600AB76 RID: 43894 RVA: 0x004010F8 File Offset: 0x003FF2F8
		public string Header { get; set; }

		// Token: 0x0600AB77 RID: 43895 RVA: 0x00401104 File Offset: 0x003FF304
		public NativeDefault(string header, string usedOrReserved)
		{
			this.Header = header;
			this.graphics = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "Gfx " + usedOrReserved + " Memory", 1, ProfilerRecorderOptions.Default);
			this.total = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "Total " + usedOrReserved + " Memory", 1, ProfilerRecorderOptions.Default);
			this.managed = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC " + usedOrReserved + " Memory", 1, ProfilerRecorderOptions.Default);
		}

		// Token: 0x0600AB78 RID: 43896 RVA: 0x00401188 File Offset: 0x003FF388
		public void AppendLastValue(StringBuilder builder)
		{
			double num = this.total.LastValueAsDouble - this.graphics.LastValueAsDouble - this.managed.LastValueAsDouble;
			builder.AppendFormat("{0:F2}", num * 9.5367431640625E-07);
		}

		// Token: 0x0600AB79 RID: 43897 RVA: 0x004011D5 File Offset: 0x003FF3D5
		public void Cleanup()
		{
			this.graphics.Dispose();
			this.total.Dispose();
			this.managed.Dispose();
		}

		// Token: 0x04007F3F RID: 32575
		[PublicizedFrom(EAccessModifier.Private)]
		public ProfilerRecorder graphics;

		// Token: 0x04007F40 RID: 32576
		[PublicizedFrom(EAccessModifier.Private)]
		public ProfilerRecorder total;

		// Token: 0x04007F41 RID: 32577
		[PublicizedFrom(EAccessModifier.Private)]
		public ProfilerRecorder managed;
	}

	// Token: 0x02001567 RID: 5479
	public class TotalTrackedPS5 : IMetric
	{
		// Token: 0x1700141E RID: 5150
		// (get) Token: 0x0600AB7A RID: 43898 RVA: 0x004011F8 File Offset: 0x003FF3F8
		// (set) Token: 0x0600AB7B RID: 43899 RVA: 0x00401200 File Offset: 0x003FF400
		public string Header { get; set; }

		// Token: 0x0600AB7C RID: 43900 RVA: 0x0040120C File Offset: 0x003FF40C
		public TotalTrackedPS5(string header, string usedOrReserved)
		{
			this.Header = header;
			this.graphics = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "Gfx " + usedOrReserved + " Memory", 1, ProfilerRecorderOptions.Default);
			this.total = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "Total " + usedOrReserved + " Memory", 1, ProfilerRecorderOptions.Default);
		}

		// Token: 0x0600AB7D RID: 43901 RVA: 0x0040126C File Offset: 0x003FF46C
		public void AppendLastValue(StringBuilder builder)
		{
			double num = this.total.LastValueAsDouble - this.graphics.LastValueAsDouble;
			builder.AppendFormat("{0:F2}", num * 9.5367431640625E-07);
		}

		// Token: 0x0600AB7E RID: 43902 RVA: 0x004012AD File Offset: 0x003FF4AD
		public void Cleanup()
		{
			this.graphics.Dispose();
			this.total.Dispose();
		}

		// Token: 0x04007F43 RID: 32579
		[PublicizedFrom(EAccessModifier.Private)]
		public ProfilerRecorder graphics;

		// Token: 0x04007F44 RID: 32580
		[PublicizedFrom(EAccessModifier.Private)]
		public ProfilerRecorder total;
	}
}
