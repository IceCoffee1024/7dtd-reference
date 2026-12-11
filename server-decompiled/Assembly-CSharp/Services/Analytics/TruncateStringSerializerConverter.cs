using System;
using Newtonsoft.Json;

namespace Services.Analytics
{
	// Token: 0x020016BA RID: 5818
	public class TruncateStringSerializerConverter : JsonConverter<string>
	{
		// Token: 0x0600B5B9 RID: 46521 RVA: 0x0043FF02 File Offset: 0x0043E102
		public TruncateStringSerializerConverter(int maxLength)
		{
			this._maxLength = maxLength;
		}

		// Token: 0x0600B5BA RID: 46522 RVA: 0x0043FF11 File Offset: 0x0043E111
		public TruncateStringSerializerConverter()
		{
			this._maxLength = 50;
		}

		// Token: 0x0600B5BB RID: 46523 RVA: 0x0043FF21 File Offset: 0x0043E121
		public override void WriteJson(JsonWriter writer, string value, JsonSerializer serializer)
		{
			if (string.IsNullOrEmpty(value))
			{
				writer.WriteNull();
				return;
			}
			writer.WriteValue((value.Length > this._maxLength) ? value.Substring(0, this._maxLength) : value);
		}

		// Token: 0x0600B5BC RID: 46524 RVA: 0x0001FF22 File Offset: 0x0001E122
		public override string ReadJson(JsonReader reader, Type objectType, string existingValue, bool hasExistingValue, JsonSerializer serializer)
		{
			return null;
		}

		// Token: 0x0400882A RID: 34858
		[PublicizedFrom(EAccessModifier.Private)]
		public const int DefaultMaxLength = 50;

		// Token: 0x0400882B RID: 34859
		[PublicizedFrom(EAccessModifier.Private)]
		public readonly int _maxLength;
	}
}
