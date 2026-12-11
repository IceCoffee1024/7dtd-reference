using System;

// Token: 0x0200142E RID: 5166
[AttributeUsage(AttributeTargets.Field)]
public class Documentation : Attribute
{
	// Token: 0x1700133B RID: 4923
	// (get) Token: 0x0600A1B5 RID: 41397 RVA: 0x003CE17D File Offset: 0x003CC37D
	public string Text { get; }

	// Token: 0x0600A1B6 RID: 41398 RVA: 0x003CE185 File Offset: 0x003CC385
	public Documentation(string value)
	{
		this.Text = value;
	}
}
