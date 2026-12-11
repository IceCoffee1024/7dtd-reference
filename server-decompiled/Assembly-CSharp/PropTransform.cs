using System;
using UnityEngine;

// Token: 0x02000195 RID: 405
public struct PropTransform : IEquatable<PropTransform>
{
	// Token: 0x06000C45 RID: 3141 RVA: 0x0004C870 File Offset: 0x0004AA70
	public static PropTransform Read(PooledBinaryReader br)
	{
		return new PropTransform
		{
			position = StreamUtils.ReadVector3(br),
			rotation = StreamUtils.ReadQuaterion(br),
			scale = StreamUtils.ReadVector3(br)
		};
	}

	// Token: 0x06000C46 RID: 3142 RVA: 0x0004C8AD File Offset: 0x0004AAAD
	public readonly void Write(PooledBinaryWriter bw)
	{
		StreamUtils.Write(bw, this.position);
		StreamUtils.Write(bw, this.rotation);
		StreamUtils.Write(bw, this.scale);
	}

	// Token: 0x06000C47 RID: 3143 RVA: 0x0004C8D3 File Offset: 0x0004AAD3
	public override string ToString()
	{
		return string.Format("position={0}, rotation={1}, scale={2}", this.position, this.rotation, this.scale);
	}

	// Token: 0x06000C48 RID: 3144 RVA: 0x0004C900 File Offset: 0x0004AB00
	public bool Equals(PropTransform other)
	{
		return this.position.Equals(other.position) && this.rotation.Equals(other.rotation) && this.scale.Equals(other.scale);
	}

	// Token: 0x06000C49 RID: 3145 RVA: 0x0004C93C File Offset: 0x0004AB3C
	public override bool Equals(object obj)
	{
		if (obj is PropTransform)
		{
			PropTransform propTransform = (PropTransform)obj;
			return this.Equals(propTransform);
		}
		return false;
	}

	// Token: 0x06000C4A RID: 3146 RVA: 0x0004C961 File Offset: 0x0004AB61
	public override int GetHashCode()
	{
		return HashCode.Combine<Vector3, Quaternion, Vector3>(this.position, this.rotation, this.scale);
	}

	// Token: 0x06000C4B RID: 3147 RVA: 0x0004C97A File Offset: 0x0004AB7A
	public static bool operator ==(PropTransform left, PropTransform right)
	{
		return left.Equals(right);
	}

	// Token: 0x06000C4C RID: 3148 RVA: 0x0004C984 File Offset: 0x0004AB84
	public static bool operator !=(PropTransform left, PropTransform right)
	{
		return !left.Equals(right);
	}

	// Token: 0x04000B10 RID: 2832
	public static readonly PropTransform identity = new PropTransform
	{
		position = Vector3.zero,
		rotation = Quaternion.identity,
		scale = Vector3.one
	};

	// Token: 0x04000B11 RID: 2833
	public Vector3 position;

	// Token: 0x04000B12 RID: 2834
	public Quaternion rotation;

	// Token: 0x04000B13 RID: 2835
	public Vector3 scale;
}
