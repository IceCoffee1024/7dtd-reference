using System;
using UnityEngine;

// Token: 0x02000B3C RID: 2876
public class ChunkCoordinates
{
	// Token: 0x06005667 RID: 22119 RVA: 0x002135A8 File Offset: 0x002117A8
	public ChunkCoordinates(int _x, int _y, int _z)
	{
		this.position = new Vector3i(_x, _y, _z);
	}

	// Token: 0x06005668 RID: 22120 RVA: 0x002135BE File Offset: 0x002117BE
	public ChunkCoordinates(ChunkCoordinates _cc)
	{
		this.position = _cc.position;
	}

	// Token: 0x06005669 RID: 22121 RVA: 0x002135D2 File Offset: 0x002117D2
	public override bool Equals(object _obj)
	{
		return _obj is ChunkCoordinates && this.position.Equals(((ChunkCoordinates)_obj).position);
	}

	// Token: 0x0600566A RID: 22122 RVA: 0x002135F4 File Offset: 0x002117F4
	public override int GetHashCode()
	{
		return this.position.x + this.position.z << 8 + this.position.y << 16;
	}

	// Token: 0x0600566B RID: 22123 RVA: 0x00213624 File Offset: 0x00211824
	public float getDistance(int _x, int _y, int _z)
	{
		int num = this.position.x - _x;
		int num2 = this.position.y - _y;
		int num3 = this.position.z - _z;
		return Mathf.Sqrt((float)(num * num + num2 * num2 + num3 * num3));
	}

	// Token: 0x0600566C RID: 22124 RVA: 0x0021366C File Offset: 0x0021186C
	public float getDistanceSquared(int _x, int _y, int _z)
	{
		int num = this.position.x - _x;
		int num2 = this.position.y - _y;
		int num3 = this.position.z - _z;
		return (float)(num * num + num2 * num2 + num3 * num3);
	}

	// Token: 0x040042F8 RID: 17144
	public Vector3i position;
}
