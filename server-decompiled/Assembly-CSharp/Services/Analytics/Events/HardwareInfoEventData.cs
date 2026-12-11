using System;
using System.Collections.Generic;
using BhvrAnalyticsServices.Attributes;
using Newtonsoft.Json;
using UnityEngine;

namespace Services.Analytics.Events
{
	// Token: 0x020016CC RID: 5836
	[EventTitle("Hardware Info")]
	public class HardwareInfoEventData : BaseEventData
	{
		// Token: 0x17001650 RID: 5712
		// (get) Token: 0x0600B658 RID: 46680 RVA: 0x00440B84 File Offset: 0x0043ED84
		public override string EventType
		{
			get
			{
				return "hardware_info";
			}
		}

		// Token: 0x17001651 RID: 5713
		// (get) Token: 0x0600B659 RID: 46681 RVA: 0x00440B8B File Offset: 0x0043ED8B
		// (set) Token: 0x0600B65A RID: 46682 RVA: 0x00440B93 File Offset: 0x0043ED93
		[JsonProperty(PropertyName = "os")]
		public string OperatingSystem
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		} = SystemInfo.operatingSystem;

		// Token: 0x17001652 RID: 5714
		// (get) Token: 0x0600B65B RID: 46683 RVA: 0x00440B9C File Offset: 0x0043ED9C
		// (set) Token: 0x0600B65C RID: 46684 RVA: 0x00440BA4 File Offset: 0x0043EDA4
		[JsonProperty(PropertyName = "cpu_data")]
		public Dictionary<string, string> CpuData
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		} = new Dictionary<string, string>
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

		// Token: 0x17001653 RID: 5715
		// (get) Token: 0x0600B65D RID: 46685 RVA: 0x00440BAD File Offset: 0x0043EDAD
		// (set) Token: 0x0600B65E RID: 46686 RVA: 0x00440BB5 File Offset: 0x0043EDB5
		[JsonProperty(PropertyName = "gpu_data")]
		public Dictionary<string, string> GpuData
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		} = new Dictionary<string, string>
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

		// Token: 0x17001654 RID: 5716
		// (get) Token: 0x0600B65F RID: 46687 RVA: 0x00440BBE File Offset: 0x0043EDBE
		// (set) Token: 0x0600B660 RID: 46688 RVA: 0x00440BC6 File Offset: 0x0043EDC6
		[JsonProperty(PropertyName = "memory_ram")]
		public int MemoryRam
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		} = SystemInfo.systemMemorySize;
	}
}
