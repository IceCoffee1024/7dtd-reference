using System;

// Token: 0x02000BE8 RID: 3048
public struct TileAreaConfig
{
	// Token: 0x06005B67 RID: 23399 RVA: 0x00235C5C File Offset: 0x00233E5C
	public void checkCoordinates(ref int _tileX, ref int _tileZ)
	{
		Vector2i vector2i = this.tileEnd - this.tileStart + new Vector2i(1, 1);
		if (_tileX < this.tileStart.x)
		{
			if (this.bWrapAroundX)
			{
				_tileX += vector2i.x;
			}
			else
			{
				_tileX = this.tileStart.x;
			}
		}
		else if (_tileX > this.tileEnd.x)
		{
			if (this.bWrapAroundX)
			{
				_tileX -= vector2i.x;
			}
			else
			{
				_tileX = this.tileEnd.x;
			}
		}
		if (_tileZ >= this.tileStart.y)
		{
			if (_tileZ > this.tileEnd.y)
			{
				if (this.bWrapAroundZ)
				{
					_tileZ -= vector2i.y;
					return;
				}
				_tileZ = this.tileEnd.y;
			}
			return;
		}
		if (this.bWrapAroundZ)
		{
			_tileZ += vector2i.y;
			return;
		}
		_tileZ = this.tileStart.y;
	}

	// Token: 0x04004726 RID: 18214
	public Vector2i tileStart;

	// Token: 0x04004727 RID: 18215
	public Vector2i tileEnd;

	// Token: 0x04004728 RID: 18216
	public int tileSizeInWorldUnits;

	// Token: 0x04004729 RID: 18217
	public bool bWrapAroundX;

	// Token: 0x0400472A RID: 18218
	public bool bWrapAroundZ;
}
