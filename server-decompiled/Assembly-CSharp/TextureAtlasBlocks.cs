using System;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine;
using UnityEngine.Scripting;

// Token: 0x02000BDE RID: 3038
[Preserve]
public class TextureAtlasBlocks : TextureAtlas
{
	// Token: 0x06005B4A RID: 23370 RVA: 0x00235324 File Offset: 0x00233524
	public override bool LoadTextureAtlas(int _idx, MeshDescriptionCollection _tac, bool _bLoadTextures)
	{
		try
		{
			this.LoadTextureAtlasFromMetadata(_idx, _tac);
		}
		catch (Exception ex)
		{
			Log.Exception(ex, string.Concat(new string[]
			{
				"Parsing file xml file for texture atlas ",
				_tac.name,
				" (",
				_idx.ToString(),
				"): ",
				ex.Message,
				")"
			}), "Engine.Terrain", new SdtdErrorCodes?(SdtdErrorCodes.XMLFailedToParse));
			Log.Error("Loading of textures aborted due to errors!");
			return false;
		}
		base.LoadTextureAtlas(_idx, _tac, _bLoadTextures);
		return true;
	}

	// Token: 0x06005B4B RID: 23371 RVA: 0x002353C4 File Offset: 0x002335C4
	[PublicizedFrom(EAccessModifier.Private)]
	public void LoadTextureAtlasFromMetadata(int _idx, MeshDescriptionCollection _tac)
	{
		XElement root = new XmlFile(_tac.meshes[_idx].MetaData).XmlDoc.Root;
		int num = 0;
		foreach (XElement xelement in root.Elements("uv"))
		{
			num = Math.Max(num, int.Parse(xelement.GetAttribute("id")));
		}
		this.uvMapping = new UVRectTiling[num + 1];
		foreach (XElement xelement2 in root.Elements("uv"))
		{
			int num2 = int.Parse(xelement2.GetAttribute("id"));
			UVRectTiling uvrectTiling = default(UVRectTiling);
			uvrectTiling.FromXML(xelement2);
			this.uvMapping[num2] = uvrectTiling;
		}
	}

	// Token: 0x06005B4C RID: 23372 RVA: 0x002354D8 File Offset: 0x002336D8
	public override void Cleanup()
	{
		if (this.diffuseTexture != null)
		{
			Resources.UnloadAsset(this.diffuseTexture);
			this.diffuseTexture = null;
		}
		if (this.normalTexture != null)
		{
			Resources.UnloadAsset(this.normalTexture);
			this.normalTexture = null;
		}
		if (this.maskTexture != null)
		{
			Resources.UnloadAsset(this.maskTexture);
			this.maskTexture = null;
		}
		if (this.maskNormalTexture != null)
		{
			Resources.UnloadAsset(this.maskNormalTexture);
			this.maskNormalTexture = null;
		}
		if (this.emissionTexture != null)
		{
			Resources.UnloadAsset(this.emissionTexture);
			this.emissionTexture = null;
		}
		if (this.specularTexture != null)
		{
			Resources.UnloadAsset(this.specularTexture);
			this.specularTexture = null;
		}
		if (this.heightTexture != null)
		{
			Resources.UnloadAsset(this.heightTexture);
			this.heightTexture = null;
		}
		if (this.occlusionTexture != null)
		{
			Resources.UnloadAsset(this.occlusionTexture);
			this.occlusionTexture = null;
		}
	}

	// Token: 0x04004707 RID: 18183
	[PublicizedFrom(EAccessModifier.Private)]
	public const int cTextureArraySize = 512;

	// Token: 0x04004708 RID: 18184
	[PublicizedFrom(EAccessModifier.Private)]
	public static int cTextureBorder = 34;

	// Token: 0x04004709 RID: 18185
	[PublicizedFrom(EAccessModifier.Private)]
	public static int cTextureSize = 8192;

	// Token: 0x02000BDF RID: 3039
	public enum WrapMode
	{
		// Token: 0x0400470B RID: 18187
		Mirror,
		// Token: 0x0400470C RID: 18188
		Wrap,
		// Token: 0x0400470D RID: 18189
		TransparentEdges
	}

	// Token: 0x02000BE0 RID: 3040
	[PublicizedFrom(EAccessModifier.Private)]
	public struct BlockUVRect
	{
		// Token: 0x06005B4E RID: 23374 RVA: 0x002355F8 File Offset: 0x002337F8
		public BlockUVRect(int _textureId, int _x, int _y, int _width, int _height, int _blocksW, int _blocksH, Color _color, bool _bGlobalUV)
		{
			this.textureId = _textureId;
			this.x = _x;
			this.y = _y;
			this.width = _width;
			this.height = _height;
			this.blocksW = _blocksW;
			this.blocksH = _blocksH;
			this.color = _color;
			this.bGlobalUV = _bGlobalUV;
		}

		// Token: 0x06005B4F RID: 23375 RVA: 0x0023564C File Offset: 0x0023384C
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"texId=",
				this.textureId.ToString(),
				" x/y=",
				this.x.ToString(),
				"/",
				this.y.ToString(),
				" w/h=",
				this.width.ToString(),
				"/",
				this.height.ToString(),
				" block W/H=",
				this.blocksW.ToString(),
				"/",
				this.blocksH.ToString()
			});
		}

		// Token: 0x0400470E RID: 18190
		public int textureId;

		// Token: 0x0400470F RID: 18191
		public int x;

		// Token: 0x04004710 RID: 18192
		public int y;

		// Token: 0x04004711 RID: 18193
		public int width;

		// Token: 0x04004712 RID: 18194
		public int height;

		// Token: 0x04004713 RID: 18195
		public int blocksW;

		// Token: 0x04004714 RID: 18196
		public int blocksH;

		// Token: 0x04004715 RID: 18197
		public Color color;

		// Token: 0x04004716 RID: 18198
		public bool bGlobalUV;
	}

	// Token: 0x02000BE1 RID: 3041
	[PublicizedFrom(EAccessModifier.Private)]
	public class BlocksTexture
	{
		// Token: 0x06005B50 RID: 23376 RVA: 0x00235704 File Offset: 0x00233904
		public override string ToString()
		{
			string[] array = new string[7];
			array[0] = "diffuse=";
			int num = 1;
			Texture2D texture2D = this.diffuse;
			array[num] = ((texture2D != null) ? texture2D.ToString() : null);
			array[2] = " normal=";
			int num2 = 3;
			Texture2D texture2D2 = this.normal;
			array[num2] = ((texture2D2 != null) ? texture2D2.ToString() : null);
			array[4] = " count=";
			array[5] = this.blocks.Count.ToString();
			array[6] = "\n";
			string text = string.Concat(array);
			for (int i = 0; i < this.blocks.Count; i++)
			{
				TextureAtlasBlocks.BlockUVRect blockUVRect = this.blocks[i];
				string text2 = text;
				TextureAtlasBlocks.BlockUVRect blockUVRect2 = blockUVRect;
				text = text2 + blockUVRect2.ToString() + "\n";
			}
			return text;
		}

		// Token: 0x04004717 RID: 18199
		public List<TextureAtlasBlocks.BlockUVRect> blocks = new List<TextureAtlasBlocks.BlockUVRect>();

		// Token: 0x04004718 RID: 18200
		public string textureName;

		// Token: 0x04004719 RID: 18201
		public Texture2D diffuse;

		// Token: 0x0400471A RID: 18202
		public Texture2D normal;

		// Token: 0x0400471B RID: 18203
		public Texture2D specular;

		// Token: 0x0400471C RID: 18204
		public Texture2D height;

		// Token: 0x0400471D RID: 18205
		public TextureAtlasBlocks.WrapMode wrapMode;

		// Token: 0x0400471E RID: 18206
		public int diffuseW;

		// Token: 0x0400471F RID: 18207
		public int diffuseH;

		// Token: 0x04004720 RID: 18208
		public Color color;
	}
}
