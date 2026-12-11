using System;
using UnityEngine;

// Token: 0x02001387 RID: 4999
[CreateAssetMenu(fileName = "MeshMorphMatrix", menuName = "Mesh Morphing/MeshMorphMatrix", order = 1)]
public class MeshMorphMatrix : ScriptableObject
{
	// Token: 0x170012D9 RID: 4825
	// (get) Token: 0x06009D54 RID: 40276 RVA: 0x003B84B6 File Offset: 0x003B66B6
	public SkinnedMeshRenderer MorphTargetsSource
	{
		get
		{
			return this.morphTargetsSource;
		}
	}

	// Token: 0x170012DA RID: 4826
	// (get) Token: 0x06009D55 RID: 40277 RVA: 0x003B84BE File Offset: 0x003B66BE
	public MeshMorphMatrix.MorphTarget[] MorphTargets
	{
		get
		{
			return this.morphTargets;
		}
	}

	// Token: 0x170012DB RID: 4827
	// (get) Token: 0x06009D56 RID: 40278 RVA: 0x003B84C6 File Offset: 0x003B66C6
	public MeshMorphMatrix.MeshData[] Meshes
	{
		get
		{
			return this.meshes;
		}
	}

	// Token: 0x170012DC RID: 4828
	// (get) Token: 0x06009D57 RID: 40279 RVA: 0x003B84CE File Offset: 0x003B66CE
	public MeshMorph[] MorphedMeshes
	{
		get
		{
			return this.morphedMeshes;
		}
	}

	// Token: 0x170012DD RID: 4829
	// (get) Token: 0x06009D58 RID: 40280 RVA: 0x003B84D6 File Offset: 0x003B66D6
	public float MaxDistance
	{
		get
		{
			return this.maxDistance;
		}
	}

	// Token: 0x170012DE RID: 4830
	// (get) Token: 0x06009D59 RID: 40281 RVA: 0x003B84DE File Offset: 0x003B66DE
	public float NormalBias
	{
		get
		{
			return this.normalBias;
		}
	}

	// Token: 0x040076B1 RID: 30385
	[SerializeField]
	[PublicizedFrom(EAccessModifier.Private)]
	public MeshMorphMatrix.MeshMorphMatrixType matrixType;

	// Token: 0x040076B2 RID: 30386
	[SerializeField]
	[PublicizedFrom(EAccessModifier.Private)]
	public SkinnedMeshRenderer morphTargetsSource;

	// Token: 0x040076B3 RID: 30387
	[SerializeField]
	[PublicizedFrom(EAccessModifier.Private)]
	public float maxDistance = 0.1f;

	// Token: 0x040076B4 RID: 30388
	[SerializeField]
	[PublicizedFrom(EAccessModifier.Private)]
	public float normalBias;

	// Token: 0x040076B5 RID: 30389
	[SerializeField]
	[PublicizedFrom(EAccessModifier.Private)]
	public MeshMorphMatrix.MorphTarget[] morphTargets;

	// Token: 0x040076B6 RID: 30390
	[SerializeField]
	[PublicizedFrom(EAccessModifier.Private)]
	public MeshMorphMatrix.MeshData[] meshes;

	// Token: 0x040076B7 RID: 30391
	[SerializeField]
	[PublicizedFrom(EAccessModifier.Private)]
	public MeshMorph[] morphedMeshes;

	// Token: 0x040076B8 RID: 30392
	[HideInInspector]
	[SerializeField]
	[PublicizedFrom(EAccessModifier.Private)]
	public bool initialized;

	// Token: 0x02001388 RID: 5000
	public enum MeshMorphMatrixType
	{
		// Token: 0x040076BA RID: 30394
		Hair,
		// Token: 0x040076BB RID: 30395
		Headgear
	}

	// Token: 0x02001389 RID: 5001
	[Serializable]
	public struct MorphTarget
	{
		// Token: 0x040076BC RID: 30396
		public int blendshapeIndex;

		// Token: 0x040076BD RID: 30397
		public string name;
	}

	// Token: 0x0200138A RID: 5002
	[Serializable]
	public struct MeshData
	{
		// Token: 0x170012DF RID: 4831
		// (get) Token: 0x06009D5B RID: 40283 RVA: 0x003B84F9 File Offset: 0x003B66F9
		public string MeshName
		{
			get
			{
				if (!(this.gameObject != null))
				{
					return "null";
				}
				return this.gameObject.name;
			}
		}

		// Token: 0x040076BE RID: 30398
		public int blendshapeIndex;

		// Token: 0x040076BF RID: 30399
		public string typeName;

		// Token: 0x040076C0 RID: 30400
		public GameObject gameObject;
	}
}
