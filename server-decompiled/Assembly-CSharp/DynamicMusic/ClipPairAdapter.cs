using System;
using System.Collections;
using System.Xml.Linq;
using MusicUtils.Enums;
using UnityEngine.Scripting;

namespace DynamicMusic
{
	// Token: 0x02001AA4 RID: 6820
	[Preserve]
	public class ClipPairAdapter : IClipAdapter
	{
		// Token: 0x170019E1 RID: 6625
		// (get) Token: 0x0600CE78 RID: 52856 RVA: 0x004B21D4 File Offset: 0x004B03D4
		// (set) Token: 0x0600CE79 RID: 52857 RVA: 0x004B21DC File Offset: 0x004B03DC
		public bool IsLoaded
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		// Token: 0x0600CE7A RID: 52858 RVA: 0x004B21E5 File Offset: 0x004B03E5
		public ClipPairAdapter()
		{
			this.clipAdapterLo = new ClipAdapter();
			this.clipAdapterHi = new ClipAdapter();
		}

		// Token: 0x0600CE7B RID: 52859 RVA: 0x004B2203 File Offset: 0x004B0403
		public float GetSample(int idx, params float[] _params)
		{
			return _params[0] * (this.clipAdapterLo.GetSample(idx, null) * (1f - _params[1]) + _params[1] * this.clipAdapterHi.GetSample(idx, null));
		}

		// Token: 0x0600CE7C RID: 52860 RVA: 0x004B2232 File Offset: 0x004B0432
		public IEnumerator Load()
		{
			yield return this.clipAdapterLo.Load();
			yield return this.clipAdapterHi.Load();
			yield break;
		}

		// Token: 0x0600CE7D RID: 52861 RVA: 0x004B2241 File Offset: 0x004B0441
		public void LoadImmediate()
		{
			this.clipAdapterLo.LoadImmediate();
			this.clipAdapterHi.LoadImmediate();
		}

		// Token: 0x0600CE7E RID: 52862 RVA: 0x004B2259 File Offset: 0x004B0459
		public void Unload()
		{
			this.clipAdapterLo.Unload();
			this.clipAdapterHi.Unload();
			this.IsLoaded = false;
		}

		// Token: 0x0600CE7F RID: 52863 RVA: 0x000027FC File Offset: 0x000009FC
		public void ParseXml(XElement _xmlNode)
		{
		}

		// Token: 0x0600CE80 RID: 52864 RVA: 0x004B2278 File Offset: 0x004B0478
		public void SetPaths(int _num, PlacementType _placement, SectionType _section, LayerType _layer, string stress = "")
		{
			this.clipAdapterLo.SetPaths(_num, _placement, _section, _layer, "Lo");
			this.clipAdapterHi.SetPaths(_num, _placement, _section, _layer, "Hi");
		}

		// Token: 0x04009CF2 RID: 40178
		[PublicizedFrom(EAccessModifier.Private)]
		public ClipAdapter clipAdapterLo;

		// Token: 0x04009CF3 RID: 40179
		[PublicizedFrom(EAccessModifier.Private)]
		public ClipAdapter clipAdapterHi;
	}
}
