using System;

namespace Platform
{
	// Token: 0x02001C61 RID: 7265
	public static class EUserBlockStateExtensions
	{
		// Token: 0x0600D799 RID: 55193 RVA: 0x004D6DA8 File Offset: 0x004D4FA8
		public static bool IsBlocked(this EUserBlockState blockState)
		{
			bool flag;
			if (blockState != EUserBlockState.NotBlocked)
			{
				if (blockState - EUserBlockState.InGame > 1)
				{
					throw new ArgumentOutOfRangeException("blockState", blockState, string.Format("{0} not implemented for {1}.{2}", "IsBlocked", "EUserBlockState", blockState));
				}
				flag = true;
			}
			else
			{
				flag = false;
			}
			return flag;
		}
	}
}
