using System;
using System.Collections.Generic;
using SharpEXR.AttributeTypes;

namespace SharpEXR
{
	// Token: 0x02001722 RID: 5922
	public class EXRHeader
	{
		// Token: 0x1700173E RID: 5950
		// (get) Token: 0x0600B8C6 RID: 47302 RVA: 0x00445D30 File Offset: 0x00443F30
		// (set) Token: 0x0600B8C7 RID: 47303 RVA: 0x00445D38 File Offset: 0x00443F38
		public Dictionary<string, EXRAttribute> Attributes
		{
			get; [PublicizedFrom(EAccessModifier.Protected)]
			set;
		}

		// Token: 0x0600B8C8 RID: 47304 RVA: 0x00445D41 File Offset: 0x00443F41
		public EXRHeader()
		{
			this.Attributes = new Dictionary<string, EXRAttribute>();
		}

		// Token: 0x0600B8C9 RID: 47305 RVA: 0x00445D54 File Offset: 0x00443F54
		public void Read(EXRFile file, IEXRReader reader)
		{
			EXRAttribute exrattribute;
			while (EXRAttribute.Read(file, reader, out exrattribute))
			{
				this.Attributes[exrattribute.Name] = exrattribute;
			}
		}

		// Token: 0x0600B8CA RID: 47306 RVA: 0x00445D80 File Offset: 0x00443F80
		public bool TryGetAttribute<T>(string name, out T result)
		{
			EXRAttribute exrattribute;
			if (!this.Attributes.TryGetValue(name, out exrattribute))
			{
				result = default(T);
				return false;
			}
			if (exrattribute.Value == null)
			{
				result = default(T);
				return !typeof(T).IsClass && !typeof(T).IsInterface && !typeof(T).IsArray;
			}
			if (typeof(T).IsAssignableFrom(exrattribute.Value.GetType()))
			{
				result = (T)((object)exrattribute.Value);
				return true;
			}
			result = default(T);
			return false;
		}

		// Token: 0x1700173F RID: 5951
		// (get) Token: 0x0600B8CB RID: 47307 RVA: 0x00445E23 File Offset: 0x00444023
		public bool IsEmpty
		{
			get
			{
				return this.Attributes.Count == 0;
			}
		}

		// Token: 0x17001740 RID: 5952
		// (get) Token: 0x0600B8CC RID: 47308 RVA: 0x00445E34 File Offset: 0x00444034
		public int ChunkCount
		{
			get
			{
				int num;
				if (!this.TryGetAttribute<int>("chunkCount", out num))
				{
					throw new EXRFormatException("Invalid or corrupt EXR header: Missing chunkCount attribute.");
				}
				return num;
			}
		}

		// Token: 0x17001741 RID: 5953
		// (get) Token: 0x0600B8CD RID: 47309 RVA: 0x00445E5C File Offset: 0x0044405C
		public Box2I DataWindow
		{
			get
			{
				Box2I box2I;
				if (!this.TryGetAttribute<Box2I>("dataWindow", out box2I))
				{
					throw new EXRFormatException("Invalid or corrupt EXR header: Missing dataWindow attribute.");
				}
				return box2I;
			}
		}

		// Token: 0x17001742 RID: 5954
		// (get) Token: 0x0600B8CE RID: 47310 RVA: 0x00445E84 File Offset: 0x00444084
		public EXRCompression Compression
		{
			get
			{
				EXRCompression exrcompression;
				if (!this.TryGetAttribute<EXRCompression>("compression", out exrcompression))
				{
					throw new EXRFormatException("Invalid or corrupt EXR header: Missing compression attribute.");
				}
				return exrcompression;
			}
		}

		// Token: 0x17001743 RID: 5955
		// (get) Token: 0x0600B8CF RID: 47311 RVA: 0x00445EAC File Offset: 0x004440AC
		public PartType Type
		{
			get
			{
				PartType partType;
				if (!this.TryGetAttribute<PartType>("type", out partType))
				{
					throw new EXRFormatException("Invalid or corrupt EXR header: Missing type attribute.");
				}
				return partType;
			}
		}

		// Token: 0x17001744 RID: 5956
		// (get) Token: 0x0600B8D0 RID: 47312 RVA: 0x00445ED4 File Offset: 0x004440D4
		public ChannelList Channels
		{
			get
			{
				ChannelList channelList;
				if (!this.TryGetAttribute<ChannelList>("channels", out channelList))
				{
					throw new EXRFormatException("Invalid or corrupt EXR header: Missing channels attribute.");
				}
				return channelList;
			}
		}

		// Token: 0x17001745 RID: 5957
		// (get) Token: 0x0600B8D1 RID: 47313 RVA: 0x00445EFC File Offset: 0x004440FC
		public Chromaticities Chromaticities
		{
			get
			{
				foreach (EXRAttribute exrattribute in this.Attributes.Values)
				{
					if (exrattribute.Type == "chromaticities" && exrattribute.Value is Chromaticities)
					{
						return (Chromaticities)exrattribute.Value;
					}
				}
				return EXRHeader.DefaultChromaticities;
			}
		}

		// Token: 0x04008A3F RID: 35391
		public static readonly Chromaticities DefaultChromaticities = new Chromaticities(0.64f, 0.33f, 0.3f, 0.6f, 0.15f, 0.06f, 0.3127f, 0.329f);
	}
}
