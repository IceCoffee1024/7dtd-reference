using System;

// Token: 0x0200164F RID: 5711
public class vp_Gameplay
{
	// Token: 0x17001531 RID: 5425
	// (get) Token: 0x0600B312 RID: 45842 RVA: 0x0042E76B File Offset: 0x0042C96B
	// (set) Token: 0x0600B313 RID: 45843 RVA: 0x0042E77B File Offset: 0x0042C97B
	public static bool isMaster
	{
		get
		{
			return !vp_Gameplay.isMultiplayer || vp_Gameplay.m_IsMaster;
		}
		set
		{
			if (!vp_Gameplay.isMultiplayer)
			{
				return;
			}
			vp_Gameplay.m_IsMaster = value;
		}
	}

	// Token: 0x04008667 RID: 34407
	public static bool isMultiplayer = false;

	// Token: 0x04008668 RID: 34408
	[PublicizedFrom(EAccessModifier.Protected)]
	public static bool m_IsMaster = true;
}
