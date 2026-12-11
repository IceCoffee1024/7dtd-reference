using System;
using UnityEngine;

// Token: 0x0200093A RID: 2362
public class PrefabDataInstance
{
	// Token: 0x17000763 RID: 1891
	// (get) Token: 0x060043FA RID: 17402 RVA: 0x001AA9EA File Offset: 0x001A8BEA
	public Vector3i boundingBoxSize
	{
		get
		{
			return this.prefab.size;
		}
	}

	// Token: 0x17000764 RID: 1892
	// (get) Token: 0x060043FB RID: 17403 RVA: 0x001AA9F8 File Offset: 0x001A8BF8
	public Vector2i CenterXZ
	{
		get
		{
			Vector2i vector2i;
			vector2i.x = this.boundingBoxPosition.x + this.prefab.size.x / 2;
			vector2i.y = this.boundingBoxPosition.z + this.prefab.size.z / 2;
			return vector2i;
		}
	}

	// Token: 0x17000765 RID: 1893
	// (get) Token: 0x060043FC RID: 17404 RVA: 0x001AAA50 File Offset: 0x001A8C50
	public Vector2 CenterXZV2
	{
		get
		{
			Vector2 vector;
			vector.x = (float)this.boundingBoxPosition.x + (float)this.prefab.size.x * 0.5f;
			vector.y = (float)this.boundingBoxPosition.z + (float)this.prefab.size.z * 0.5f;
			return vector;
		}
	}

	// Token: 0x17000766 RID: 1894
	// (get) Token: 0x060043FD RID: 17405 RVA: 0x001AAAB4 File Offset: 0x001A8CB4
	public PathAbstractions.AbstractedLocation location
	{
		get
		{
			return this.prefab.location;
		}
	}

	// Token: 0x060043FE RID: 17406 RVA: 0x001AAAC1 File Offset: 0x001A8CC1
	public PrefabDataInstance(int _id, Vector3i _position, byte _rotation, PrefabData _prefabData)
	{
		this.id = _id;
		this.prefab = _prefabData;
		this.boundingBoxPosition = _position;
		this.rotation = _rotation;
		this.previewColor = PrefabDataInstance.previewColorDefault;
	}

	// Token: 0x04003720 RID: 14112
	public int id;

	// Token: 0x04003721 RID: 14113
	public PrefabData prefab;

	// Token: 0x04003722 RID: 14114
	public Vector3i boundingBoxPosition;

	// Token: 0x04003723 RID: 14115
	public byte rotation;

	// Token: 0x04003724 RID: 14116
	public Color32 previewColor;

	// Token: 0x04003725 RID: 14117
	[PublicizedFrom(EAccessModifier.Private)]
	public static readonly Color32 previewColorDefault = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
}
