using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000196 RID: 406
[Serializable]
public struct PropValue : IEquatable<PropValue>
{
	// Token: 0x170000F1 RID: 241
	// (get) Token: 0x06000C4E RID: 3150 RVA: 0x0004C9D3 File Offset: 0x0004ABD3
	// (set) Token: 0x06000C4F RID: 3151 RVA: 0x0004C9E0 File Offset: 0x0004ABE0
	public Vector3 position
	{
		get
		{
			return this.transform.position;
		}
		set
		{
			this.transform.position = value;
		}
	}

	// Token: 0x170000F2 RID: 242
	// (get) Token: 0x06000C50 RID: 3152 RVA: 0x0004C9EE File Offset: 0x0004ABEE
	// (set) Token: 0x06000C51 RID: 3153 RVA: 0x0004C9FB File Offset: 0x0004ABFB
	public Quaternion rotation
	{
		get
		{
			return this.transform.rotation;
		}
		set
		{
			this.transform.rotation = value;
		}
	}

	// Token: 0x170000F3 RID: 243
	// (get) Token: 0x06000C52 RID: 3154 RVA: 0x0004CA09 File Offset: 0x0004AC09
	// (set) Token: 0x06000C53 RID: 3155 RVA: 0x0004CA16 File Offset: 0x0004AC16
	public Vector3 scale
	{
		get
		{
			return this.transform.scale;
		}
		set
		{
			this.transform.scale = value;
		}
	}

	// Token: 0x170000F4 RID: 244
	// (get) Token: 0x06000C54 RID: 3156 RVA: 0x0004CA24 File Offset: 0x0004AC24
	public bool IsAir
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get
		{
			return this.blockValue.isair;
		}
	}

	// Token: 0x06000C55 RID: 3157 RVA: 0x0004CA34 File Offset: 0x0004AC34
	public static PropValue Read(PooledBinaryReader br)
	{
		return new PropValue
		{
			transform = PropTransform.Read(br),
			blockValue = BlockValue.Read(br)
		};
	}

	// Token: 0x06000C56 RID: 3158 RVA: 0x0004CA64 File Offset: 0x0004AC64
	public readonly void Write(PooledBinaryWriter bw)
	{
		this.transform.Write(bw);
		this.blockValue.Write(bw);
	}

	// Token: 0x06000C57 RID: 3159 RVA: 0x0004CA7E File Offset: 0x0004AC7E
	public override string ToString()
	{
		return string.Format("transform=[{0}], blockValue=[{1}]", this.transform, this.blockValue);
	}

	// Token: 0x06000C58 RID: 3160 RVA: 0x0004CAA0 File Offset: 0x0004ACA0
	public bool Equals(PropValue other)
	{
		return this.transform.Equals(other.transform) && this.blockValue.Equals(other.blockValue);
	}

	// Token: 0x06000C59 RID: 3161 RVA: 0x0004CAC8 File Offset: 0x0004ACC8
	public override bool Equals(object obj)
	{
		if (obj is PropValue)
		{
			PropValue propValue = (PropValue)obj;
			return this.Equals(propValue);
		}
		return false;
	}

	// Token: 0x06000C5A RID: 3162 RVA: 0x0004CAED File Offset: 0x0004ACED
	public override int GetHashCode()
	{
		return HashCode.Combine<PropTransform, BlockValue>(this.transform, this.blockValue);
	}

	// Token: 0x06000C5B RID: 3163 RVA: 0x0004CB00 File Offset: 0x0004AD00
	public static bool operator ==(PropValue left, PropValue right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000C5C RID: 3164 RVA: 0x0004CB0A File Offset: 0x0004AD0A
	public static bool operator !=(PropValue left, PropValue right)
	{
		return !left.Equals(right);
	}

	// Token: 0x04000B14 RID: 2836
	public static readonly PropValue AIR = new PropValue
	{
		transform = PropTransform.identity,
		blockValue = BlockValue.Air
	};

	// Token: 0x04000B15 RID: 2837
	public PropTransform transform;

	// Token: 0x04000B16 RID: 2838
	public BlockValue blockValue;
}
