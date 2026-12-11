using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000976 RID: 2422
public class SimpleMeshInfo
{
	// Token: 0x06004656 RID: 18006 RVA: 0x001BFE66 File Offset: 0x001BE066
	public SimpleMeshInfo(string[] _meshNames, Mesh[] _meshes, float _offsetY, Material _mat, List<ImposterCanvas> _signs)
	{
		this.meshNames = _meshNames;
		this.meshes = _meshes;
		this.offsetY = _offsetY;
		this.mat = _mat;
		this.signs = _signs;
	}

	// Token: 0x040038E7 RID: 14567
	public string[] meshNames;

	// Token: 0x040038E8 RID: 14568
	public Mesh[] meshes;

	// Token: 0x040038E9 RID: 14569
	public readonly float offsetY;

	// Token: 0x040038EA RID: 14570
	public readonly Material mat;

	// Token: 0x040038EB RID: 14571
	public List<ImposterCanvas> signs;
}
