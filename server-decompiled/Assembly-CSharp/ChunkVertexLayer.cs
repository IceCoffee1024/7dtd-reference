using System;
using UnityEngine;

// Token: 0x02000B5F RID: 2911
public class ChunkVertexLayer : IMemoryPoolableObject
{
	// Token: 0x060057A7 RID: 22439 RVA: 0x0021DB4C File Offset: 0x0021BD4C
	public ChunkVertexLayer()
	{
		this.wPow = 4;
		this.hPow = 4;
		int num = 1 << this.wPow;
		int num2 = 1 << this.hPow;
		this.m_Vertices = new Vector3[num * num2];
		this.yPos = new float[num * num2];
		this.valid = new bool[num * num2];
	}

	// Token: 0x060057A8 RID: 22440 RVA: 0x0021DBB0 File Offset: 0x0021BDB0
	public void Reset()
	{
		for (int i = 0; i < this.valid.Length; i++)
		{
			this.m_Vertices[i] = Vector3.zero;
			this.yPos[i] = 0f;
			this.valid[i] = false;
		}
	}

	// Token: 0x060057A9 RID: 22441 RVA: 0x000027FC File Offset: 0x000009FC
	public void Cleanup()
	{
	}

	// Token: 0x060057AA RID: 22442 RVA: 0x0021DBF8 File Offset: 0x0021BDF8
	public bool getAt(int _x, int _y, out Vector3 _vec)
	{
		int num = _x + (_y << this.wPow);
		return this.getAt(num, out _vec);
	}

	// Token: 0x060057AB RID: 22443 RVA: 0x0021DC1B File Offset: 0x0021BE1B
	public bool getAt(int _offs, out Vector3 _vec)
	{
		_vec = this.m_Vertices[_offs];
		return this.valid[_offs];
	}

	// Token: 0x060057AC RID: 22444 RVA: 0x0021DC38 File Offset: 0x0021BE38
	public void setAt(int _x, int _y, Vector3 _v)
	{
		int num = _x + (_y << this.wPow);
		this.m_Vertices[num] = _v;
		this.valid[num] = true;
	}

	// Token: 0x060057AD RID: 22445 RVA: 0x0021DC6C File Offset: 0x0021BE6C
	public bool getYPosAt(int _x, int _y, out float _ypos)
	{
		int num = _x + (_y << this.wPow);
		return this.getYPosAt(num, out _ypos);
	}

	// Token: 0x060057AE RID: 22446 RVA: 0x0021DC8F File Offset: 0x0021BE8F
	public bool getYPosAt(int _offs, out float _ypos)
	{
		_ypos = this.yPos[_offs];
		return this.valid[_offs];
	}

	// Token: 0x060057AF RID: 22447 RVA: 0x0021DCA4 File Offset: 0x0021BEA4
	public void setYPosAt(int _x, int _y, float _ypos)
	{
		int num = _x + (_y << this.wPow);
		this.yPos[num] = _ypos;
		this.valid[num] = true;
	}

	// Token: 0x060057B0 RID: 22448 RVA: 0x0021DCD1 File Offset: 0x0021BED1
	public void setInvalid(int _offs)
	{
		this.valid[_offs] = false;
	}

	// Token: 0x060057B1 RID: 22449 RVA: 0x0021DCDC File Offset: 0x0021BEDC
	public int GetUsedMem()
	{
		return this.m_Vertices.Length * 13 + 8;
	}

	// Token: 0x04004424 RID: 17444
	[PublicizedFrom(EAccessModifier.Private)]
	public Vector3[] m_Vertices;

	// Token: 0x04004425 RID: 17445
	[PublicizedFrom(EAccessModifier.Private)]
	public float[] yPos;

	// Token: 0x04004426 RID: 17446
	[PublicizedFrom(EAccessModifier.Private)]
	public bool[] valid;

	// Token: 0x04004427 RID: 17447
	[PublicizedFrom(EAccessModifier.Private)]
	public int wPow;

	// Token: 0x04004428 RID: 17448
	[PublicizedFrom(EAccessModifier.Private)]
	public int hPow;

	// Token: 0x04004429 RID: 17449
	public static int InstanceCount;
}
