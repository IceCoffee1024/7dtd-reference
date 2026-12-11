using System;

// Token: 0x020013C1 RID: 5057
public static class BackedArrayHandleModeExtensions
{
	// Token: 0x06009F03 RID: 40707 RVA: 0x003C2D74 File Offset: 0x003C0F74
	public static bool CanRead(this BackedArrayHandleMode mode)
	{
		bool flag;
		if (mode != BackedArrayHandleMode.ReadOnly)
		{
			if (mode != BackedArrayHandleMode.ReadWrite)
			{
				throw new ArgumentOutOfRangeException("mode", mode, string.Format("Unknown mode: {0}", mode));
			}
			flag = true;
		}
		else
		{
			flag = true;
		}
		return flag;
	}

	// Token: 0x06009F04 RID: 40708 RVA: 0x003C2DB4 File Offset: 0x003C0FB4
	public static bool CanWrite(this BackedArrayHandleMode mode)
	{
		bool flag;
		if (mode != BackedArrayHandleMode.ReadOnly)
		{
			if (mode != BackedArrayHandleMode.ReadWrite)
			{
				throw new ArgumentOutOfRangeException("mode", mode, string.Format("Unknown mode: {0}", mode));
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
