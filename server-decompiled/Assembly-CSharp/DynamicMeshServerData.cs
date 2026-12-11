using System;

// Token: 0x02000393 RID: 915
public abstract class DynamicMeshServerData : NetPackage
{
	// Token: 0x06001B2B RID: 6955
	public abstract bool Prechecks();

	// Token: 0x06001B2C RID: 6956 RVA: 0x0005F95C File Offset: 0x0005DB5C
	[PublicizedFrom(EAccessModifier.Protected)]
	public DynamicMeshServerData()
	{
	}

	// Token: 0x04001187 RID: 4487
	public int X;

	// Token: 0x04001188 RID: 4488
	public int Z;
}
