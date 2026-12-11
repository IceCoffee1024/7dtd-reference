using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Token: 0x02000ACF RID: 2767
[CreateAssetMenu]
public class SignFontConfiguration : ScriptableObject
{
	// Token: 0x04004036 RID: 16438
	public List<SignFontConfiguration.FontInfo> fontInfos = new List<SignFontConfiguration.FontInfo>();

	// Token: 0x02000AD0 RID: 2768
	[Serializable]
	public class FontInfo
	{
		// Token: 0x04004037 RID: 16439
		public string name;

		// Token: 0x04004038 RID: 16440
		public TMP_FontAsset fontAsset;
	}
}
