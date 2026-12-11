using System;

namespace GearVariants
{
	// Token: 0x02001754 RID: 5972
	public static class GearFitNaming
	{
		// Token: 0x0600B9FE RID: 47614 RVA: 0x00449E2C File Offset: 0x0044802C
		public static string MeshName(string part, string variant)
		{
			if (!string.IsNullOrEmpty(variant))
			{
				return part + "_" + variant;
			}
			return part;
		}

		// Token: 0x0600B9FF RID: 47615 RVA: 0x00449E44 File Offset: 0x00448044
		public static string VariantOf(string childName, string part)
		{
			if (string.IsNullOrEmpty(childName) || string.IsNullOrEmpty(part))
			{
				return null;
			}
			if (string.Equals(childName, part, StringComparison.Ordinal))
			{
				return "";
			}
			string text = part + "_";
			if (!childName.StartsWith(text, StringComparison.Ordinal))
			{
				return null;
			}
			int length = text.Length;
			string text2 = childName.Substring(length, childName.Length - length);
			if (!string.IsNullOrEmpty(text2))
			{
				return text2;
			}
			return null;
		}

		// Token: 0x04008AEA RID: 35562
		public const string BodyChild = "body";

		// Token: 0x04008AEB RID: 35563
		public const string HeadChild = "head";

		// Token: 0x04008AEC RID: 35564
		public const string HandsChild = "hands";

		// Token: 0x04008AED RID: 35565
		public const string FeetChild = "feet";
	}
}
