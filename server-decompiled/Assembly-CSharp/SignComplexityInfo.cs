using System;
using System.Collections.Generic;

// Token: 0x02000AAD RID: 2733
public struct SignComplexityInfo
{
	// Token: 0x17000904 RID: 2308
	// (get) Token: 0x060051EF RID: 20975 RVA: 0x001F5FD5 File Offset: 0x001F41D5
	public bool IsValid
	{
		get
		{
			return this.ComplexityByLayer != null;
		}
	}

	// Token: 0x17000905 RID: 2309
	// (get) Token: 0x060051F0 RID: 20976 RVA: 0x001F5FE0 File Offset: 0x001F41E0
	public static SignComplexityInfo Invalid
	{
		get
		{
			return new SignComplexityInfo(0f, null, default(LayerStackInfo));
		}
	}

	// Token: 0x060051F1 RID: 20977 RVA: 0x001F6001 File Offset: 0x001F4201
	public SignComplexityInfo(float totalComplexity, Dictionary<SignData.SignLayer, LayerComplexityInfo> complexityByLayer, LayerStackInfo stackInfo)
	{
		this.TotalComplexity = totalComplexity;
		this.ComplexityByLayer = complexityByLayer;
		this.StackInfo = stackInfo;
	}

	// Token: 0x060051F2 RID: 20978 RVA: 0x001F6018 File Offset: 0x001F4218
	public bool TryGetLayerComplexityInfo(SignData.SignLayer layer, out LayerComplexityInfo layerComplexityInfo)
	{
		layerComplexityInfo = default(LayerComplexityInfo);
		return layer != null && this.ComplexityByLayer != null && this.ComplexityByLayer.TryGetValue(layer, out layerComplexityInfo);
	}

	// Token: 0x04003F54 RID: 16212
	public readonly float TotalComplexity;

	// Token: 0x04003F55 RID: 16213
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly Dictionary<SignData.SignLayer, LayerComplexityInfo> ComplexityByLayer;

	// Token: 0x04003F56 RID: 16214
	public readonly LayerStackInfo StackInfo;
}
