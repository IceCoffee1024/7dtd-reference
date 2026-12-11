using System;
using System.Collections;
using System.Xml.Linq;
using MusicUtils;
using MusicUtils.Enums;
using Unity.Profiling;
using UnityEngine.Scripting;

namespace DynamicMusic
{
	// Token: 0x02001AA2 RID: 6818
	[Preserve]
	public class ClipAdapter : IClipAdapter
	{
		// Token: 0x0600CE68 RID: 52840 RVA: 0x004B1F74 File Offset: 0x004B0174
		public float GetSample(int idx, params float[] _params)
		{
			if (idx % 4096 == 0)
			{
				this.reader.Position = 2 * idx;
				this.reader.Read(this.sampleData, 4096);
			}
			return this.sampleData[idx % 4096];
		}

		// Token: 0x170019DE RID: 6622
		// (get) Token: 0x0600CE69 RID: 52841 RVA: 0x004B1FB1 File Offset: 0x004B01B1
		// (set) Token: 0x0600CE6A RID: 52842 RVA: 0x004B1FB9 File Offset: 0x004B01B9
		public bool IsLoaded
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		// Token: 0x0600CE6B RID: 52843 RVA: 0x004B1FC2 File Offset: 0x004B01C2
		public IEnumerator Load()
		{
			using (ClipAdapter.s_LoadMarker.Auto())
			{
				this.reader = new WaveReader(this.path);
				this.sampleData = MemoryPools.poolFloat.Alloc(4096);
				this.IsLoaded = true;
			}
			yield return null;
			yield break;
		}

		// Token: 0x0600CE6C RID: 52844 RVA: 0x004B1FD4 File Offset: 0x004B01D4
		public void LoadImmediate()
		{
			using (ClipAdapter.s_LoadImmediateMarker.Auto())
			{
				this.reader = new WaveReader(this.path);
				this.sampleData = MemoryPools.poolFloat.Alloc(4096);
				this.IsLoaded = true;
			}
		}

		// Token: 0x0600CE6D RID: 52845 RVA: 0x004B203C File Offset: 0x004B023C
		public void Unload()
		{
			MemoryPools.poolFloat.Free(this.sampleData);
			this.sampleData = null;
			this.reader.Cleanup();
			this.reader = null;
			this.IsLoaded = false;
		}

		// Token: 0x0600CE6E RID: 52846 RVA: 0x004B206E File Offset: 0x004B026E
		public void ParseXml(XElement _xmlNode)
		{
			this.path = _xmlNode.GetAttribute("value");
		}

		// Token: 0x0600CE6F RID: 52847 RVA: 0x004B2088 File Offset: 0x004B0288
		public void SetPaths(int _num, PlacementType _placement, SectionType _section, LayerType _layer, string stress = "")
		{
			this.path = string.Concat(new string[]
			{
				GameIO.GetApplicationPath(),
				"/Data/Music/",
				_num.ToString("000"),
				DMSConstants.PlacementAbbrv[_placement],
				DMSConstants.SectionAbbrvs[_section],
				DMSConstants.LayerAbbrvs[_layer],
				stress,
				".wav"
			});
		}

		// Token: 0x04009CE8 RID: 40168
		[PublicizedFrom(EAccessModifier.Private)]
		public static readonly ProfilerMarker s_LoadMarker = new ProfilerMarker("DynamicMusic.ClipAdapter.Load");

		// Token: 0x04009CE9 RID: 40169
		[PublicizedFrom(EAccessModifier.Private)]
		public static readonly ProfilerMarker s_LoadImmediateMarker = new ProfilerMarker("DynamicMusic.ClipAdapter.LoadImmediate");

		// Token: 0x04009CEA RID: 40170
		[PublicizedFrom(EAccessModifier.Private)]
		public const int bufferSize = 4096;

		// Token: 0x04009CEB RID: 40171
		[PublicizedFrom(EAccessModifier.Private)]
		public string path;

		// Token: 0x04009CEC RID: 40172
		[PublicizedFrom(EAccessModifier.Private)]
		public float[] sampleData;

		// Token: 0x04009CED RID: 40173
		[PublicizedFrom(EAccessModifier.Private)]
		public WaveReader reader;
	}
}
