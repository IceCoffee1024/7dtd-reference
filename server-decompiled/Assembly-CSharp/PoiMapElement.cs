using System;
using System.Collections.Generic;

// Token: 0x02000C20 RID: 3104
public class PoiMapElement
{
	// Token: 0x06005E11 RID: 24081 RVA: 0x0024B768 File Offset: 0x00249968
	public PoiMapElement(uint _color, string _name, BlockValue _blockValue, BlockValue _blockBelow, int _iSO, int _ypos, int _yposFill, int _iST)
	{
		this.m_sModelName = _name;
		this.m_uColorId = _color;
		this.m_YPos = _ypos;
		this.m_YPosFill = _yposFill;
		this.m_BlockValue = _blockValue;
		this.m_BlockBelow = _blockBelow;
	}

	// Token: 0x06005E12 RID: 24082 RVA: 0x0024B7BE File Offset: 0x002499BE
	public PoiMapDecal GetDecal(int _index)
	{
		if (_index >= 0 && _index < this.decals.Count)
		{
			return this.decals[_index];
		}
		return null;
	}

	// Token: 0x06005E13 RID: 24083 RVA: 0x0024B7E0 File Offset: 0x002499E0
	public PoiMapDecal GetRandomDecal(GameRandom _random)
	{
		for (int i = 0; i < this.decals.Count; i++)
		{
			PoiMapDecal poiMapDecal = this.decals[i];
			if (_random.RandomFloat < poiMapDecal.m_Prob)
			{
				return poiMapDecal;
			}
		}
		return null;
	}

	// Token: 0x06005E14 RID: 24084 RVA: 0x0024B824 File Offset: 0x00249A24
	public PoiMapBlock GetRandomBlockOnTop(GameRandom _random)
	{
		for (int i = 0; i < this.blocksOnTop.Count; i++)
		{
			PoiMapBlock poiMapBlock = this.blocksOnTop[i];
			if (_random.RandomFloat < poiMapBlock.m_Prob)
			{
				return poiMapBlock;
			}
		}
		return null;
	}

	// Token: 0x04004904 RID: 18692
	public uint m_uColorId;

	// Token: 0x04004905 RID: 18693
	public string m_sModelName;

	// Token: 0x04004906 RID: 18694
	public BlockValue m_BlockValue;

	// Token: 0x04004907 RID: 18695
	public BlockValue m_BlockBelow;

	// Token: 0x04004908 RID: 18696
	public int m_YPos;

	// Token: 0x04004909 RID: 18697
	public int m_YPosFill;

	// Token: 0x0400490A RID: 18698
	public List<PoiMapDecal> decals = new List<PoiMapDecal>();

	// Token: 0x0400490B RID: 18699
	public List<PoiMapBlock> blocksOnTop = new List<PoiMapBlock>();
}
