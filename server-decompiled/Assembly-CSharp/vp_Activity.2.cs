using System;

// Token: 0x02001579 RID: 5497
public class vp_Activity<V> : vp_Activity
{
	// Token: 0x0600AC39 RID: 44089 RVA: 0x004061C9 File Offset: 0x004043C9
	public vp_Activity(string name)
		: base(name)
	{
	}

	// Token: 0x0600AC3A RID: 44090 RVA: 0x004061D2 File Offset: 0x004043D2
	public bool TryStart<T>(T argument)
	{
		if (this.m_Active)
		{
			return false;
		}
		this.m_Argument = argument;
		return base.TryStart(true);
	}
}
