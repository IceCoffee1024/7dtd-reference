using System;
using System.Collections.Generic;
using System.Xml.Linq;
using MusicUtils.Enums;
using UniLinq;

namespace DynamicMusic
{
	// Token: 0x02001A8F RID: 6799
	public abstract class AbstractConfiguration : IConfiguration
	{
		// Token: 0x170019C8 RID: 6600
		// (get) Token: 0x0600CDF4 RID: 52724 RVA: 0x004B0E84 File Offset: 0x004AF084
		// (set) Token: 0x0600CDF5 RID: 52725 RVA: 0x004B0E8C File Offset: 0x004AF08C
		public virtual IList<SectionType> Sections
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x0600CDF6 RID: 52726
		public abstract int CountFor(LayerType _layer);

		// Token: 0x0600CDF7 RID: 52727 RVA: 0x004B0E95 File Offset: 0x004AF095
		public AbstractConfiguration()
		{
			this.Sections = new List<SectionType>();
			AbstractConfiguration.AllConfigurations.Add(this);
		}

		// Token: 0x0600CDF8 RID: 52728 RVA: 0x004B0EB3 File Offset: 0x004AF0B3
		public static AbstractConfiguration CreateWrapper(string _type)
		{
			return (AbstractConfiguration)Activator.CreateInstance(ReflectionHelpers.GetTypeWithPrefix("DynamicMusic.", _type));
		}

		// Token: 0x0600CDF9 RID: 52729 RVA: 0x004B0ECC File Offset: 0x004AF0CC
		public virtual void ParseFromXml(XElement _xmlNode)
		{
			foreach (string text in _xmlNode.GetAttribute("sections").Split(',', StringSplitOptions.None))
			{
				this.Sections.Add(EnumUtils.Parse<SectionType>(text, false));
			}
		}

		// Token: 0x0600CDFA RID: 52730 RVA: 0x004B0F18 File Offset: 0x004AF118
		public static T Get<T>(SectionType _sectionType) where T : IConfiguration
		{
			List<T> list = AbstractConfiguration.AllConfigurations.OfType<T>().ToList<T>().FindAll((T c) => c.Sections.Contains(_sectionType));
			if (list.Count <= 0)
			{
				return default(T);
			}
			return list[AbstractConfiguration.rng.RandomRange(list.Count)];
		}

		// Token: 0x0600CDFB RID: 52731 RVA: 0x004B0F7C File Offset: 0x004AF17C
		public static int GetBufferSize(SectionType _sectionType, LayerType _layerType)
		{
			IEnumerable<int> enumerable = from c in AbstractConfiguration.AllConfigurations.OfType<IConfiguration>()
				where c.Sections.Contains(_sectionType)
				select c.CountFor(_layerType);
			if (enumerable != null && enumerable.Count<int>() != 0)
			{
				return enumerable.Max();
			}
			return 0;
		}

		// Token: 0x04009CA0 RID: 40096
		public static IList<AbstractConfiguration> AllConfigurations = new List<AbstractConfiguration>();

		// Token: 0x04009CA1 RID: 40097
		[PublicizedFrom(EAccessModifier.Protected)]
		public static GameRandom rng = GameRandomManager.Instance.CreateGameRandom();
	}
}
