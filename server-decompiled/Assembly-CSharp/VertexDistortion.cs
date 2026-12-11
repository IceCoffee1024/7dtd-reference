using System;

// Token: 0x02000BF9 RID: 3065
public class VertexDistortion
{
	// Token: 0x06005BB6 RID: 23478 RVA: 0x00238F78 File Offset: 0x00237178
	[PublicizedFrom(EAccessModifier.Private)]
	static VertexDistortion()
	{
		for (int i = 0; i < VertexDistortion.arrayB.Length; i++)
		{
			VertexDistortion.arrayB[i] *= 1.5f;
		}
	}

	// Token: 0x04004799 RID: 18329
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly float[] arrayB = new float[] { 0f, 0.2f, 0.15f, 0.1f, 0.1f, 0.1f, 0.1f, 0.1f, 0.1f };
}
