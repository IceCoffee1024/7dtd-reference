using System;
using MusicUtils.Enums;

namespace DynamicMusic
{
	// Token: 0x02001AF2 RID: 6898
	public interface ISectionLayer : IPlayable, ILayerable, IConfigurable, ICleanable
	{
		// Token: 0x0600CFDC RID: 53212
		void SetParentSection(SectionType _sectionType);
	}
}
