using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using MusicUtils.Enums;
using UnityEngine.Scripting;

namespace DynamicMusic
{
	// Token: 0x02001A96 RID: 6806
	[Preserve]
	public abstract class Content
	{
		// Token: 0x0600CE08 RID: 52744 RVA: 0x004B103B File Offset: 0x004AF23B
		public Content()
		{
			Content.AllContent.Add(this);
		}

		// Token: 0x170019C9 RID: 6601
		// (get) Token: 0x0600CE09 RID: 52745 RVA: 0x004B104E File Offset: 0x004AF24E
		// (set) Token: 0x0600CE0A RID: 52746 RVA: 0x004B1056 File Offset: 0x004AF256
		public string Name
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x170019CA RID: 6602
		// (get) Token: 0x0600CE0B RID: 52747 RVA: 0x004B105F File Offset: 0x004AF25F
		// (set) Token: 0x0600CE0C RID: 52748 RVA: 0x004B1067 File Offset: 0x004AF267
		public SectionType Section
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x170019CB RID: 6603
		// (get) Token: 0x0600CE0D RID: 52749 RVA: 0x004B1070 File Offset: 0x004AF270
		// (set) Token: 0x0600CE0E RID: 52750 RVA: 0x004B1078 File Offset: 0x004AF278
		public virtual bool IsLoaded
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x0600CE0F RID: 52751
		[Preserve]
		public abstract IEnumerator Load();

		// Token: 0x0600CE10 RID: 52752
		[Preserve]
		public abstract void Unload();

		// Token: 0x0600CE11 RID: 52753 RVA: 0x004B1081 File Offset: 0x004AF281
		[Preserve]
		public static Content CreateWrapper(string _type)
		{
			return (Content)Activator.CreateInstance(ReflectionHelpers.GetTypeWithPrefix("DynamicMusic.", _type));
		}

		// Token: 0x0600CE12 RID: 52754 RVA: 0x004B1098 File Offset: 0x004AF298
		public virtual void ParseFromXml(XElement _xmlNode)
		{
			this.Name = _xmlNode.GetAttribute("name");
		}

		// Token: 0x04009CB7 RID: 40119
		public static Dictionary<SectionType, int> SamplesFor = new Dictionary<SectionType, int>();

		// Token: 0x04009CB8 RID: 40120
		public static Dictionary<SectionType, string> SourcePathFor = new Dictionary<SectionType, string>();

		// Token: 0x04009CB9 RID: 40121
		[PublicizedFrom(EAccessModifier.Protected)]
		public static GameRandom rng = GameRandomManager.Instance.CreateGameRandom();

		// Token: 0x04009CBA RID: 40122
		public static List<Content> AllContent = new List<Content>();
	}
}
