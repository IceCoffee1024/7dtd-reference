using System;
using MusicUtils.Enums;

namespace DynamicMusic
{
	// Token: 0x02001AE6 RID: 6886
	public interface IMultiNotifiableFilter : INotifiable, INotifiableFilter<MusicActionType, SectionType>, INotifiable<MusicActionType>, IFilter<SectionType>
	{
	}
}
