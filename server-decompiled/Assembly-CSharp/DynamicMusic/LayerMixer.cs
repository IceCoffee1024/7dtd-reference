using System;
using System.Collections;
using System.Collections.Generic;
using MusicUtils.Enums;
using UniLinq;
using UnityEngine.Scripting;

namespace DynamicMusic
{
	// Token: 0x02001AC1 RID: 6849
	[Preserve]
	public abstract class LayerMixer<ConfigType> : ILayerMixer where ConfigType : IConfiguration
	{
		// Token: 0x170019FD RID: 6653
		// (get) Token: 0x0600CF18 RID: 53016 RVA: 0x004B45BA File Offset: 0x004B27BA
		// (set) Token: 0x0600CF19 RID: 53017 RVA: 0x004B45C2 File Offset: 0x004B27C2
		public SectionType Sect { get; set; }

		// Token: 0x0600CF1A RID: 53018 RVA: 0x004B45CB File Offset: 0x004B27CB
		public LayerMixer()
		{
			this.clipSetsFor = new EnumDictionary<LayerType, List<LayeredContent>>();
		}

		// Token: 0x170019FE RID: 6654
		public abstract float this[int _idx] { get; }

		// Token: 0x0600CF1C RID: 53020 RVA: 0x004B45DE File Offset: 0x004B27DE
		public virtual IEnumerator Load()
		{
			Log.Out(string.Format("Loading new config for {0}...", this.Sect));
			this.config = AbstractConfiguration.Get<ConfigType>(this.Sect);
			if (this.config == null)
			{
				Log.Warning(string.Format("{0} pulled a null config", this.Sect));
			}
			this.clipSetsFor.Clear();
			yield return null;
			yield break;
		}

		// Token: 0x0600CF1D RID: 53021 RVA: 0x004B45F0 File Offset: 0x004B27F0
		public void Unload()
		{
			this.clipSetsFor.Values.ToList<List<LayeredContent>>().ForEach(delegate(List<LayeredContent> list)
			{
				list.ToList<LayeredContent>().ForEach(delegate(LayeredContent e)
				{
					e.Unload();
				});
			});
			this.clipSetsFor.Clear();
			Log.Out(string.Format("unloaded ClipSets on {0}", this.Sect));
		}

		// Token: 0x04009D4C RID: 40268
		[PublicizedFrom(EAccessModifier.Protected)]
		public ConfigType config;

		// Token: 0x04009D4D RID: 40269
		[PublicizedFrom(EAccessModifier.Protected)]
		public EnumDictionary<LayerType, List<LayeredContent>> clipSetsFor;
	}
}
