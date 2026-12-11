using System;
using System.Collections;
using System.Xml.Linq;
using MusicUtils.Enums;

namespace DynamicMusic
{
	// Token: 0x02001ADB RID: 6875
	public interface IClipAdapter
	{
		// Token: 0x0600CFB0 RID: 53168
		float GetSample(int idx, params float[] _params);

		// Token: 0x17001A19 RID: 6681
		// (get) Token: 0x0600CFB1 RID: 53169
		bool IsLoaded { get; }

		// Token: 0x0600CFB2 RID: 53170
		IEnumerator Load();

		// Token: 0x0600CFB3 RID: 53171
		void LoadImmediate();

		// Token: 0x0600CFB4 RID: 53172
		void Unload();

		// Token: 0x0600CFB5 RID: 53173
		void SetPaths(int _num, PlacementType _placement, SectionType _section, LayerType _layer, string stress = "");

		// Token: 0x0600CFB6 RID: 53174
		void ParseXml(XElement _xmlNode);
	}
}
