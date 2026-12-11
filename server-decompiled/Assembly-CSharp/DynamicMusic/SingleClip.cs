using System;
using System.Collections;
using System.Xml.Linq;
using MusicUtils.Enums;
using UnityEngine;
using UnityEngine.Scripting;

namespace DynamicMusic
{
	// Token: 0x02001AB3 RID: 6835
	[Preserve]
	public class SingleClip : Content
	{
		// Token: 0x170019EE RID: 6638
		// (get) Token: 0x0600CEC7 RID: 52935 RVA: 0x004B32A8 File Offset: 0x004B14A8
		// (set) Token: 0x0600CEC8 RID: 52936 RVA: 0x004B32B0 File Offset: 0x004B14B0
		public AudioClip Clip
		{
			get; [PublicizedFrom(EAccessModifier.Private)]
			set;
		}

		// Token: 0x0600CEC9 RID: 52937 RVA: 0x004B32B9 File Offset: 0x004B14B9
		public override void Unload()
		{
			this.Clip.UnloadAudioData();
			this.IsLoaded = false;
		}

		// Token: 0x0600CECA RID: 52938 RVA: 0x004B32CE File Offset: 0x004B14CE
		public override IEnumerator Load()
		{
			if (!this.IsLoaded)
			{
				SingleClip.<>c__DisplayClass6_0 CS$<>8__locals1 = new SingleClip.<>c__DisplayClass6_0();
				CS$<>8__locals1.requestTask = LoadManager.LoadAsset<AudioClip>(this.path, null, null, false, false, false);
				yield return new WaitUntil(() => CS$<>8__locals1.requestTask.IsDone);
				this.Clip = CS$<>8__locals1.requestTask.Asset;
				CS$<>8__locals1 = null;
			}
			this.IsLoaded = true;
			yield break;
		}

		// Token: 0x0600CECB RID: 52939 RVA: 0x004B32DD File Offset: 0x004B14DD
		public override void ParseFromXml(XElement _xmlNode)
		{
			base.ParseFromXml(_xmlNode);
			base.Section = EnumUtils.Parse<SectionType>(_xmlNode.GetAttribute("section"), false);
			this.path = _xmlNode.GetAttribute("path");
		}

		// Token: 0x04009D14 RID: 40212
		[PublicizedFrom(EAccessModifier.Private)]
		public string path;
	}
}
