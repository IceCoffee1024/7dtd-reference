using System;
using MusicUtils.Enums;

namespace DynamicMusic
{
	// Token: 0x02001AF3 RID: 6899
	public interface ISectionSelector : INotifiable<MusicActionType>, ISelector<SectionType>
	{
	}
}
