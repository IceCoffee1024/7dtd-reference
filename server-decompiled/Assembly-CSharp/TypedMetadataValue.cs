using System;

// Token: 0x0200058A RID: 1418
public class TypedMetadataValue
{
	// Token: 0x06002EA7 RID: 11943 RVA: 0x00127938 File Offset: 0x00125B38
	public static TypedMetadataValue.TypeTag StringToTag(string str)
	{
		TypedMetadataValue.TypeTag typeTag;
		if (!(str == "float"))
		{
			if (!(str == "int"))
			{
				if (!(str == "string"))
				{
					typeTag = TypedMetadataValue.TypeTag.None;
				}
				else
				{
					typeTag = TypedMetadataValue.TypeTag.String;
				}
			}
			else
			{
				typeTag = TypedMetadataValue.TypeTag.Integer;
			}
		}
		else
		{
			typeTag = TypedMetadataValue.TypeTag.Float;
		}
		return typeTag;
	}

	// Token: 0x06002EA8 RID: 11944 RVA: 0x0012797D File Offset: 0x00125B7D
	public TypedMetadataValue.TypeTag GetTypeTag()
	{
		return this.typeTag;
	}

	// Token: 0x06002EA9 RID: 11945 RVA: 0x00127985 File Offset: 0x00125B85
	[PublicizedFrom(EAccessModifier.Private)]
	public TypedMetadataValue(object val, TypedMetadataValue.TypeTag tag)
	{
		this.typeTag = tag;
		this.value = val;
	}

	// Token: 0x06002EAA RID: 11946 RVA: 0x0012799B File Offset: 0x00125B9B
	public static bool TryCreate(object val, TypedMetadataValue.TypeTag tag, out TypedMetadataValue result)
	{
		if (!TypedMetadataValue.ValueMatchesTag(val, tag))
		{
			result = null;
			return false;
		}
		result = new TypedMetadataValue(val, tag);
		return true;
	}

	// Token: 0x06002EAB RID: 11947 RVA: 0x001279B5 File Offset: 0x00125BB5
	public object GetValue()
	{
		return this.value;
	}

	// Token: 0x06002EAC RID: 11948 RVA: 0x001279BD File Offset: 0x00125BBD
	public bool SetValue(object val)
	{
		if (TypedMetadataValue.ValueMatchesTag(val, this.typeTag))
		{
			this.value = val;
			return true;
		}
		return false;
	}

	// Token: 0x06002EAD RID: 11949 RVA: 0x001279D7 File Offset: 0x00125BD7
	[PublicizedFrom(EAccessModifier.Private)]
	public static bool ValueMatchesTag(object val, TypedMetadataValue.TypeTag tag)
	{
		if (val == null)
		{
			return false;
		}
		switch (tag)
		{
		case TypedMetadataValue.TypeTag.Float:
			return val is float;
		case TypedMetadataValue.TypeTag.Integer:
			return val is int;
		case TypedMetadataValue.TypeTag.String:
			return val is string;
		default:
			return false;
		}
	}

	// Token: 0x06002EAE RID: 11950 RVA: 0x00127A14 File Offset: 0x00125C14
	public static void Write(TypedMetadataValue tmv, PooledBinaryWriter writer)
	{
		if (tmv == null)
		{
			return;
		}
		writer.Write((int)tmv.typeTag);
		switch (tmv.typeTag)
		{
		case TypedMetadataValue.TypeTag.Float:
			writer.Write((float)tmv.value);
			return;
		case TypedMetadataValue.TypeTag.Integer:
			writer.Write((int)tmv.value);
			return;
		case TypedMetadataValue.TypeTag.String:
			writer.Write((string)tmv.value);
			return;
		default:
			return;
		}
	}

	// Token: 0x06002EAF RID: 11951 RVA: 0x00127A84 File Offset: 0x00125C84
	public static TypedMetadataValue Read(PooledBinaryReader reader)
	{
		object obj = null;
		TypedMetadataValue.TypeTag typeTag = (TypedMetadataValue.TypeTag)reader.ReadInt32();
		switch (typeTag)
		{
		case TypedMetadataValue.TypeTag.Float:
			obj = reader.ReadSingle();
			break;
		case TypedMetadataValue.TypeTag.Integer:
			obj = reader.ReadInt32();
			break;
		case TypedMetadataValue.TypeTag.String:
			obj = reader.ReadString();
			break;
		}
		return new TypedMetadataValue(obj, typeTag);
	}

	// Token: 0x06002EB0 RID: 11952 RVA: 0x00127ADC File Offset: 0x00125CDC
	public override bool Equals(object other)
	{
		TypedMetadataValue typedMetadataValue = other as TypedMetadataValue;
		return typedMetadataValue != null && this.typeTag == typedMetadataValue.typeTag && this.value.Equals(typedMetadataValue.value);
	}

	// Token: 0x06002EB1 RID: 11953 RVA: 0x0001100B File Offset: 0x0000F20B
	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	// Token: 0x06002EB2 RID: 11954 RVA: 0x00127B14 File Offset: 0x00125D14
	public TypedMetadataValue Clone()
	{
		TypedMetadataValue.TypeTag typeTag = this.typeTag;
		return new TypedMetadataValue(this.value, this.typeTag);
	}

	// Token: 0x04002403 RID: 9219
	[PublicizedFrom(EAccessModifier.Private)]
	public readonly TypedMetadataValue.TypeTag typeTag;

	// Token: 0x04002404 RID: 9220
	[PublicizedFrom(EAccessModifier.Private)]
	public object value;

	// Token: 0x0200058B RID: 1419
	public enum TypeTag
	{
		// Token: 0x04002406 RID: 9222
		None,
		// Token: 0x04002407 RID: 9223
		Float,
		// Token: 0x04002408 RID: 9224
		Integer,
		// Token: 0x04002409 RID: 9225
		String
	}
}
