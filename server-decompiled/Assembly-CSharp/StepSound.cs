using System;

// Token: 0x02000198 RID: 408
public class StepSound
{
	// Token: 0x06000C5F RID: 3167 RVA: 0x0004CB5B File Offset: 0x0004AD5B
	public StepSound(string _name)
	{
		this.name = _name;
	}

	// Token: 0x06000C60 RID: 3168 RVA: 0x0004CB6A File Offset: 0x0004AD6A
	public static StepSound FromString(string _name)
	{
		return new StepSound(_name);
	}

	// Token: 0x04000B19 RID: 2841
	public static StepSound stone = new StepSound("stone");

	// Token: 0x04000B1A RID: 2842
	public string name;
}
