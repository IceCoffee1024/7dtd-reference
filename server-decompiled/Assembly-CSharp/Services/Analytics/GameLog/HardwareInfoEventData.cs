using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

namespace Services.Analytics.GameLog
{
	// Token: 0x020016BD RID: 5821
	public class HardwareInfoEventData : BaseEventData
	{
		// Token: 0x1700160A RID: 5642
		// (get) Token: 0x0600B5C6 RID: 46534 RVA: 0x00440000 File Offset: 0x0043E200
		public override string EventType
		{
			get
			{
				return "HardwareInfo";
			}
		}

		// Token: 0x1700160B RID: 5643
		// (get) Token: 0x0600B5C7 RID: 46535 RVA: 0x00440007 File Offset: 0x0043E207
		// (set) Token: 0x0600B5C8 RID: 46536 RVA: 0x0044000F File Offset: 0x0043E20F
		[JsonProperty(PropertyName = "os")]
		public string OperatingSystem
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		} = SystemInfo.operatingSystem;

		// Token: 0x1700160C RID: 5644
		// (get) Token: 0x0600B5C9 RID: 46537 RVA: 0x00440018 File Offset: 0x0043E218
		// (set) Token: 0x0600B5CA RID: 46538 RVA: 0x00440020 File Offset: 0x0043E220
		[JsonProperty(PropertyName = "osFamily")]
		public string OperatingSystemFamily
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		} = SystemInfo.operatingSystemFamily.ToString();

		// Token: 0x1700160D RID: 5645
		// (get) Token: 0x0600B5CB RID: 46539 RVA: 0x00440029 File Offset: 0x0043E229
		// (set) Token: 0x0600B5CC RID: 46540 RVA: 0x00440031 File Offset: 0x0043E231
		[JsonProperty(PropertyName = "cpuData")]
		public Dictionary<string, string> CpuData
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		} = new Dictionary<string, string>(StringComparer.Ordinal)
		{
			{
				"type",
				SystemInfo.processorType
			},
			{
				"count",
				SystemInfo.processorCount.ToString()
			}
		};

		// Token: 0x1700160E RID: 5646
		// (get) Token: 0x0600B5CD RID: 46541 RVA: 0x0044003A File Offset: 0x0043E23A
		// (set) Token: 0x0600B5CE RID: 46542 RVA: 0x00440042 File Offset: 0x0043E242
		[JsonProperty(PropertyName = "gpuData")]
		public Dictionary<string, string> GpuData
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		} = new Dictionary<string, string>(StringComparer.Ordinal)
		{
			{
				"name",
				SystemInfo.graphicsDeviceName
			},
			{
				"type",
				SystemInfo.graphicsDeviceType.ToString()
			},
			{
				"version",
				SystemInfo.graphicsDeviceVersion
			},
			{
				"memory",
				SystemInfo.graphicsMemorySize.ToString()
			},
			{
				"vendor",
				SystemInfo.graphicsDeviceVendor
			}
		};

		// Token: 0x1700160F RID: 5647
		// (get) Token: 0x0600B5CF RID: 46543 RVA: 0x0044004B File Offset: 0x0043E24B
		// (set) Token: 0x0600B5D0 RID: 46544 RVA: 0x00440053 File Offset: 0x0043E253
		[JsonProperty(PropertyName = "memoryRamMb")]
		public int MemoryRamMb
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		} = SystemInfo.systemMemorySize;
	}
}
