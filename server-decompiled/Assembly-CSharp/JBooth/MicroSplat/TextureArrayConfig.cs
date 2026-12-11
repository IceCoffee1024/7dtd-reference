using System;
using System.Collections.Generic;
using UnityEngine;

namespace JBooth.MicroSplat
{
	// Token: 0x02001DC4 RID: 7620
	[CreateAssetMenu(menuName = "MicroSplat/Texture Array Config", order = 1)]
	[ExecuteInEditMode]
	public class TextureArrayConfig : ScriptableObject
	{
		// Token: 0x0600E114 RID: 57620 RVA: 0x00010C96 File Offset: 0x0000EE96
		public bool IsScatter()
		{
			return false;
		}

		// Token: 0x0600E115 RID: 57621 RVA: 0x00010C96 File Offset: 0x0000EE96
		public bool IsDecal()
		{
			return false;
		}

		// Token: 0x0600E116 RID: 57622 RVA: 0x00501AE0 File Offset: 0x004FFCE0
		[PublicizedFrom(EAccessModifier.Private)]
		public void Awake()
		{
			TextureArrayConfig.sAllConfigs.Add(this);
		}

		// Token: 0x0600E117 RID: 57623 RVA: 0x00501AED File Offset: 0x004FFCED
		[PublicizedFrom(EAccessModifier.Private)]
		public void OnDestroy()
		{
			TextureArrayConfig.sAllConfigs.Remove(this);
		}

		// Token: 0x0600E118 RID: 57624 RVA: 0x00501AFC File Offset: 0x004FFCFC
		public static TextureArrayConfig FindConfig(Texture2DArray diffuse)
		{
			for (int i = 0; i < TextureArrayConfig.sAllConfigs.Count; i++)
			{
				if (TextureArrayConfig.sAllConfigs[i].diffuseArray == diffuse)
				{
					return TextureArrayConfig.sAllConfigs[i];
				}
			}
			return null;
		}

		// Token: 0x0400A9C2 RID: 43458
		public bool diffuseIsLinear;

		// Token: 0x0400A9C3 RID: 43459
		[HideInInspector]
		public bool antiTileArray;

		// Token: 0x0400A9C4 RID: 43460
		[HideInInspector]
		public bool emisMetalArray;

		// Token: 0x0400A9C5 RID: 43461
		public bool traxArray;

		// Token: 0x0400A9C6 RID: 43462
		[HideInInspector]
		public TextureArrayConfig.TextureMode textureMode = TextureArrayConfig.TextureMode.PBR;

		// Token: 0x0400A9C7 RID: 43463
		[HideInInspector]
		public TextureArrayConfig.ClusterMode clusterMode;

		// Token: 0x0400A9C8 RID: 43464
		[HideInInspector]
		public TextureArrayConfig.PackingMode packingMode;

		// Token: 0x0400A9C9 RID: 43465
		[HideInInspector]
		public TextureArrayConfig.PBRWorkflow pbrWorkflow;

		// Token: 0x0400A9CA RID: 43466
		[HideInInspector]
		public int hash;

		// Token: 0x0400A9CB RID: 43467
		[PublicizedFrom(EAccessModifier.Private)]
		[NonSerialized]
		public static List<TextureArrayConfig> sAllConfigs = new List<TextureArrayConfig>();

		// Token: 0x0400A9CC RID: 43468
		[HideInInspector]
		public Texture2DArray splatArray;

		// Token: 0x0400A9CD RID: 43469
		[HideInInspector]
		public Texture2DArray diffuseArray;

		// Token: 0x0400A9CE RID: 43470
		[HideInInspector]
		public Texture2DArray normalSAOArray;

		// Token: 0x0400A9CF RID: 43471
		[HideInInspector]
		public Texture2DArray smoothAOArray;

		// Token: 0x0400A9D0 RID: 43472
		[HideInInspector]
		public Texture2DArray specularArray;

		// Token: 0x0400A9D1 RID: 43473
		[HideInInspector]
		public Texture2DArray diffuseArray2;

		// Token: 0x0400A9D2 RID: 43474
		[HideInInspector]
		public Texture2DArray normalSAOArray2;

		// Token: 0x0400A9D3 RID: 43475
		[HideInInspector]
		public Texture2DArray smoothAOArray2;

		// Token: 0x0400A9D4 RID: 43476
		[HideInInspector]
		public Texture2DArray specularArray2;

		// Token: 0x0400A9D5 RID: 43477
		[HideInInspector]
		public Texture2DArray diffuseArray3;

		// Token: 0x0400A9D6 RID: 43478
		[HideInInspector]
		public Texture2DArray normalSAOArray3;

		// Token: 0x0400A9D7 RID: 43479
		[HideInInspector]
		public Texture2DArray smoothAOArray3;

		// Token: 0x0400A9D8 RID: 43480
		[HideInInspector]
		public Texture2DArray specularArray3;

		// Token: 0x0400A9D9 RID: 43481
		[HideInInspector]
		public Texture2DArray emisArray;

		// Token: 0x0400A9DA RID: 43482
		[HideInInspector]
		public Texture2DArray emisArray2;

		// Token: 0x0400A9DB RID: 43483
		[HideInInspector]
		public Texture2DArray emisArray3;

		// Token: 0x0400A9DC RID: 43484
		public TextureArrayConfig.TextureArrayGroup defaultTextureSettings = new TextureArrayConfig.TextureArrayGroup();

		// Token: 0x0400A9DD RID: 43485
		public List<TextureArrayConfig.PlatformTextureOverride> platformOverrides = new List<TextureArrayConfig.PlatformTextureOverride>();

		// Token: 0x0400A9DE RID: 43486
		public TextureArrayConfig.SourceTextureSize sourceTextureSize;

		// Token: 0x0400A9DF RID: 43487
		[HideInInspector]
		public TextureArrayConfig.AllTextureChannel allTextureChannelHeight = TextureArrayConfig.AllTextureChannel.G;

		// Token: 0x0400A9E0 RID: 43488
		[HideInInspector]
		public TextureArrayConfig.AllTextureChannel allTextureChannelSmoothness = TextureArrayConfig.AllTextureChannel.G;

		// Token: 0x0400A9E1 RID: 43489
		[HideInInspector]
		public TextureArrayConfig.AllTextureChannel allTextureChannelAO = TextureArrayConfig.AllTextureChannel.G;

		// Token: 0x0400A9E2 RID: 43490
		[HideInInspector]
		public List<TextureArrayConfig.TextureEntry> sourceTextures = new List<TextureArrayConfig.TextureEntry>();

		// Token: 0x0400A9E3 RID: 43491
		[HideInInspector]
		public List<TextureArrayConfig.TextureEntry> sourceTextures2 = new List<TextureArrayConfig.TextureEntry>();

		// Token: 0x0400A9E4 RID: 43492
		[HideInInspector]
		public List<TextureArrayConfig.TextureEntry> sourceTextures3 = new List<TextureArrayConfig.TextureEntry>();

		// Token: 0x02001DC5 RID: 7621
		public enum AllTextureChannel
		{
			// Token: 0x0400A9E6 RID: 43494
			R,
			// Token: 0x0400A9E7 RID: 43495
			G,
			// Token: 0x0400A9E8 RID: 43496
			B,
			// Token: 0x0400A9E9 RID: 43497
			A,
			// Token: 0x0400A9EA RID: 43498
			Custom
		}

		// Token: 0x02001DC6 RID: 7622
		public enum TextureChannel
		{
			// Token: 0x0400A9EC RID: 43500
			R,
			// Token: 0x0400A9ED RID: 43501
			G,
			// Token: 0x0400A9EE RID: 43502
			B,
			// Token: 0x0400A9EF RID: 43503
			A
		}

		// Token: 0x02001DC7 RID: 7623
		public enum Compression
		{
			// Token: 0x0400A9F1 RID: 43505
			AutomaticCompressed,
			// Token: 0x0400A9F2 RID: 43506
			ForceDXT,
			// Token: 0x0400A9F3 RID: 43507
			ForcePVR,
			// Token: 0x0400A9F4 RID: 43508
			ForceETC2,
			// Token: 0x0400A9F5 RID: 43509
			ForceASTC,
			// Token: 0x0400A9F6 RID: 43510
			ForceCrunch,
			// Token: 0x0400A9F7 RID: 43511
			Uncompressed
		}

		// Token: 0x02001DC8 RID: 7624
		public enum TextureSize
		{
			// Token: 0x0400A9F9 RID: 43513
			k4096 = 4096,
			// Token: 0x0400A9FA RID: 43514
			k2048 = 2048,
			// Token: 0x0400A9FB RID: 43515
			k1024 = 1024,
			// Token: 0x0400A9FC RID: 43516
			k512 = 512,
			// Token: 0x0400A9FD RID: 43517
			k256 = 256,
			// Token: 0x0400A9FE RID: 43518
			k128 = 128,
			// Token: 0x0400A9FF RID: 43519
			k64 = 64,
			// Token: 0x0400AA00 RID: 43520
			k32 = 32
		}

		// Token: 0x02001DC9 RID: 7625
		[Serializable]
		public class TextureArraySettings
		{
			// Token: 0x0600E11B RID: 57627 RVA: 0x00501BB6 File Offset: 0x004FFDB6
			public TextureArraySettings(TextureArrayConfig.TextureSize s, TextureArrayConfig.Compression c, FilterMode f, int a = 1)
			{
				this.textureSize = s;
				this.compression = c;
				this.filterMode = f;
				this.Aniso = a;
			}

			// Token: 0x0400AA01 RID: 43521
			public TextureArrayConfig.TextureSize textureSize;

			// Token: 0x0400AA02 RID: 43522
			public TextureArrayConfig.Compression compression;

			// Token: 0x0400AA03 RID: 43523
			public FilterMode filterMode;

			// Token: 0x0400AA04 RID: 43524
			[Range(0f, 16f)]
			public int Aniso = 1;
		}

		// Token: 0x02001DCA RID: 7626
		public enum PBRWorkflow
		{
			// Token: 0x0400AA06 RID: 43526
			Metallic,
			// Token: 0x0400AA07 RID: 43527
			Specular
		}

		// Token: 0x02001DCB RID: 7627
		public enum PackingMode
		{
			// Token: 0x0400AA09 RID: 43529
			Fastest,
			// Token: 0x0400AA0A RID: 43530
			Quality
		}

		// Token: 0x02001DCC RID: 7628
		public enum SourceTextureSize
		{
			// Token: 0x0400AA0C RID: 43532
			Unchanged,
			// Token: 0x0400AA0D RID: 43533
			k32 = 32,
			// Token: 0x0400AA0E RID: 43534
			k256 = 256
		}

		// Token: 0x02001DCD RID: 7629
		public enum TextureMode
		{
			// Token: 0x0400AA10 RID: 43536
			Basic,
			// Token: 0x0400AA11 RID: 43537
			PBR
		}

		// Token: 0x02001DCE RID: 7630
		public enum ClusterMode
		{
			// Token: 0x0400AA13 RID: 43539
			None,
			// Token: 0x0400AA14 RID: 43540
			TwoVariations,
			// Token: 0x0400AA15 RID: 43541
			ThreeVariations
		}

		// Token: 0x02001DCF RID: 7631
		[Serializable]
		public class TextureArrayGroup
		{
			// Token: 0x0400AA16 RID: 43542
			public TextureArrayConfig.TextureArraySettings diffuseSettings = new TextureArrayConfig.TextureArraySettings(TextureArrayConfig.TextureSize.k1024, TextureArrayConfig.Compression.AutomaticCompressed, FilterMode.Bilinear, 1);

			// Token: 0x0400AA17 RID: 43543
			public TextureArrayConfig.TextureArraySettings normalSettings = new TextureArrayConfig.TextureArraySettings(TextureArrayConfig.TextureSize.k1024, TextureArrayConfig.Compression.AutomaticCompressed, FilterMode.Trilinear, 1);

			// Token: 0x0400AA18 RID: 43544
			public TextureArrayConfig.TextureArraySettings smoothSettings = new TextureArrayConfig.TextureArraySettings(TextureArrayConfig.TextureSize.k1024, TextureArrayConfig.Compression.AutomaticCompressed, FilterMode.Bilinear, 1);

			// Token: 0x0400AA19 RID: 43545
			public TextureArrayConfig.TextureArraySettings antiTileSettings = new TextureArrayConfig.TextureArraySettings(TextureArrayConfig.TextureSize.k1024, TextureArrayConfig.Compression.AutomaticCompressed, FilterMode.Bilinear, 1);

			// Token: 0x0400AA1A RID: 43546
			public TextureArrayConfig.TextureArraySettings emissiveSettings = new TextureArrayConfig.TextureArraySettings(TextureArrayConfig.TextureSize.k1024, TextureArrayConfig.Compression.AutomaticCompressed, FilterMode.Bilinear, 1);

			// Token: 0x0400AA1B RID: 43547
			public TextureArrayConfig.TextureArraySettings specularSettings = new TextureArrayConfig.TextureArraySettings(TextureArrayConfig.TextureSize.k1024, TextureArrayConfig.Compression.AutomaticCompressed, FilterMode.Bilinear, 1);

			// Token: 0x0400AA1C RID: 43548
			public TextureArrayConfig.TextureArraySettings traxDiffuseSettings = new TextureArrayConfig.TextureArraySettings(TextureArrayConfig.TextureSize.k1024, TextureArrayConfig.Compression.AutomaticCompressed, FilterMode.Bilinear, 1);

			// Token: 0x0400AA1D RID: 43549
			public TextureArrayConfig.TextureArraySettings traxNormalSettings = new TextureArrayConfig.TextureArraySettings(TextureArrayConfig.TextureSize.k1024, TextureArrayConfig.Compression.AutomaticCompressed, FilterMode.Bilinear, 1);

			// Token: 0x0400AA1E RID: 43550
			public TextureArrayConfig.TextureArraySettings decalSplatSettings = new TextureArrayConfig.TextureArraySettings(TextureArrayConfig.TextureSize.k1024, TextureArrayConfig.Compression.AutomaticCompressed, FilterMode.Bilinear, 1);
		}

		// Token: 0x02001DD0 RID: 7632
		[Serializable]
		public class PlatformTextureOverride
		{
			// Token: 0x0400AA1F RID: 43551
			public TextureArrayConfig.TextureArrayGroup settings = new TextureArrayConfig.TextureArrayGroup();
		}

		// Token: 0x02001DD1 RID: 7633
		[Serializable]
		public class TextureEntry
		{
			// Token: 0x0600E11E RID: 57630 RVA: 0x00501CB8 File Offset: 0x004FFEB8
			public void Reset()
			{
				this.diffuse = null;
				this.height = null;
				this.normal = null;
				this.smoothness = null;
				this.specular = null;
				this.ao = null;
				this.isRoughness = false;
				this.detailNoise = null;
				this.distanceNoise = null;
				this.metal = null;
				this.emis = null;
				this.heightChannel = TextureArrayConfig.TextureChannel.G;
				this.smoothnessChannel = TextureArrayConfig.TextureChannel.G;
				this.aoChannel = TextureArrayConfig.TextureChannel.G;
				this.distanceChannel = TextureArrayConfig.TextureChannel.G;
				this.detailChannel = TextureArrayConfig.TextureChannel.G;
				this.traxDiffuse = null;
				this.traxNormal = null;
				this.traxHeight = null;
				this.traxSmoothness = null;
				this.traxAO = null;
				this.traxHeightChannel = TextureArrayConfig.TextureChannel.G;
				this.traxSmoothnessChannel = TextureArrayConfig.TextureChannel.G;
				this.traxAOChannel = TextureArrayConfig.TextureChannel.G;
				this.splat = null;
			}

			// Token: 0x0600E11F RID: 57631 RVA: 0x00501D74 File Offset: 0x004FFF74
			public bool HasTextures(TextureArrayConfig.PBRWorkflow wf)
			{
				if (wf == TextureArrayConfig.PBRWorkflow.Specular)
				{
					return this.diffuse != null || this.height != null || this.normal != null || this.smoothness != null || this.specular != null || this.ao != null;
				}
				return this.diffuse != null || this.height != null || this.normal != null || this.smoothness != null || this.metal != null || this.ao != null;
			}

			// Token: 0x0400AA20 RID: 43552
			public Texture2D diffuse;

			// Token: 0x0400AA21 RID: 43553
			public Texture2D height;

			// Token: 0x0400AA22 RID: 43554
			public TextureArrayConfig.TextureChannel heightChannel = TextureArrayConfig.TextureChannel.G;

			// Token: 0x0400AA23 RID: 43555
			public Texture2D normal;

			// Token: 0x0400AA24 RID: 43556
			public Texture2D smoothness;

			// Token: 0x0400AA25 RID: 43557
			public TextureArrayConfig.TextureChannel smoothnessChannel = TextureArrayConfig.TextureChannel.G;

			// Token: 0x0400AA26 RID: 43558
			public bool isRoughness;

			// Token: 0x0400AA27 RID: 43559
			public Texture2D ao;

			// Token: 0x0400AA28 RID: 43560
			public TextureArrayConfig.TextureChannel aoChannel = TextureArrayConfig.TextureChannel.G;

			// Token: 0x0400AA29 RID: 43561
			public Texture2D emis;

			// Token: 0x0400AA2A RID: 43562
			public Texture2D metal;

			// Token: 0x0400AA2B RID: 43563
			public TextureArrayConfig.TextureChannel metalChannel = TextureArrayConfig.TextureChannel.G;

			// Token: 0x0400AA2C RID: 43564
			public Texture2D specular;

			// Token: 0x0400AA2D RID: 43565
			public Texture2D noiseNormal;

			// Token: 0x0400AA2E RID: 43566
			public Texture2D detailNoise;

			// Token: 0x0400AA2F RID: 43567
			public TextureArrayConfig.TextureChannel detailChannel = TextureArrayConfig.TextureChannel.G;

			// Token: 0x0400AA30 RID: 43568
			public Texture2D distanceNoise;

			// Token: 0x0400AA31 RID: 43569
			public TextureArrayConfig.TextureChannel distanceChannel = TextureArrayConfig.TextureChannel.G;

			// Token: 0x0400AA32 RID: 43570
			public Texture2D traxDiffuse;

			// Token: 0x0400AA33 RID: 43571
			public Texture2D traxHeight;

			// Token: 0x0400AA34 RID: 43572
			public TextureArrayConfig.TextureChannel traxHeightChannel = TextureArrayConfig.TextureChannel.G;

			// Token: 0x0400AA35 RID: 43573
			public Texture2D traxNormal;

			// Token: 0x0400AA36 RID: 43574
			public Texture2D traxSmoothness;

			// Token: 0x0400AA37 RID: 43575
			public TextureArrayConfig.TextureChannel traxSmoothnessChannel = TextureArrayConfig.TextureChannel.G;

			// Token: 0x0400AA38 RID: 43576
			public bool traxIsRoughness;

			// Token: 0x0400AA39 RID: 43577
			public Texture2D traxAO;

			// Token: 0x0400AA3A RID: 43578
			public TextureArrayConfig.TextureChannel traxAOChannel = TextureArrayConfig.TextureChannel.G;

			// Token: 0x0400AA3B RID: 43579
			public Texture2D splat;
		}
	}
}
