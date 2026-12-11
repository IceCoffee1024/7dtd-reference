using System;

// Token: 0x0200064A RID: 1610
public interface IMeshGenerator
{
	// Token: 0x06003461 RID: 13409
	bool IsLayerEmpty(int _layerIdx);

	// Token: 0x06003462 RID: 13410
	bool IsLayerEmpty(int _startLayerIdx, int _endLayerIdx);
}
