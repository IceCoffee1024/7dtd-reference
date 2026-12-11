using System;
using UnityEngine;

// Token: 0x02001500 RID: 5376
public class TextureAtlas
{
	// Token: 0x0600A84D RID: 43085 RVA: 0x003EBBD7 File Offset: 0x003E9DD7
	public TextureAtlas()
		: this(true)
	{
	}

	// Token: 0x0600A84E RID: 43086 RVA: 0x003EBBE0 File Offset: 0x003E9DE0
	public TextureAtlas(bool _bDestroyTextures)
	{
		this.bDestroyTextures = _bDestroyTextures;
	}

	// Token: 0x0600A84F RID: 43087 RVA: 0x003EBBFC File Offset: 0x003E9DFC
	public virtual bool LoadTextureAtlas(int _idx, MeshDescriptionCollection _tac, bool _bLoadTextures)
	{
		if (_bLoadTextures)
		{
			MeshDescription meshDescription = _tac.Meshes[_idx];
			this.diffuseTexture = meshDescription.TexDiffuse;
			this.normalTexture = meshDescription.TexNormal;
			this.specularTexture = meshDescription.TexSpecular;
			this.emissionTexture = meshDescription.TexEmission;
			this.heightTexture = meshDescription.TexHeight;
			this.occlusionTexture = meshDescription.TexOcclusion;
			this.maskTexture = meshDescription.TexMask;
			this.maskNormalTexture = meshDescription.TexMaskNormal;
		}
		return true;
	}

	// Token: 0x0600A850 RID: 43088 RVA: 0x000027FC File Offset: 0x000009FC
	public virtual void Cleanup()
	{
	}

	// Token: 0x04007CE9 RID: 31977
	public Texture diffuseTexture;

	// Token: 0x04007CEA RID: 31978
	public Texture normalTexture;

	// Token: 0x04007CEB RID: 31979
	public Texture specularTexture;

	// Token: 0x04007CEC RID: 31980
	public Texture emissionTexture;

	// Token: 0x04007CED RID: 31981
	public Texture heightTexture;

	// Token: 0x04007CEE RID: 31982
	public Texture occlusionTexture;

	// Token: 0x04007CEF RID: 31983
	public Texture2D maskTexture;

	// Token: 0x04007CF0 RID: 31984
	public Texture2D maskNormalTexture;

	// Token: 0x04007CF1 RID: 31985
	public UVRectTiling[] uvMapping = new UVRectTiling[0];

	// Token: 0x04007CF2 RID: 31986
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool bDestroyTextures;
}
