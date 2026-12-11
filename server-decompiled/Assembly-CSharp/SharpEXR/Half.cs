using System;
using System.Diagnostics;
using System.Globalization;

namespace SharpEXR
{
	// Token: 0x0200172B RID: 5931
	[Serializable]
	public struct Half : IComparable, IFormattable, IConvertible, IComparable<Half>, IEquatable<Half>
	{
		// Token: 0x0600B91C RID: 47388 RVA: 0x004478F4 File Offset: 0x00445AF4
		public Half(float value)
		{
			this = HalfHelper.SingleToHalf(value);
		}

		// Token: 0x0600B91D RID: 47389 RVA: 0x00447902 File Offset: 0x00445B02
		public Half(int value)
		{
			this = new Half((float)value);
		}

		// Token: 0x0600B91E RID: 47390 RVA: 0x00447902 File Offset: 0x00445B02
		public Half(long value)
		{
			this = new Half((float)value);
		}

		// Token: 0x0600B91F RID: 47391 RVA: 0x00447902 File Offset: 0x00445B02
		public Half(double value)
		{
			this = new Half((float)value);
		}

		// Token: 0x0600B920 RID: 47392 RVA: 0x0044790C File Offset: 0x00445B0C
		public Half(decimal value)
		{
			this = new Half((float)value);
		}

		// Token: 0x0600B921 RID: 47393 RVA: 0x0044791B File Offset: 0x00445B1B
		public Half(uint value)
		{
			this = new Half(value);
		}

		// Token: 0x0600B922 RID: 47394 RVA: 0x0044791B File Offset: 0x00445B1B
		public Half(ulong value)
		{
			this = new Half(value);
		}

		// Token: 0x0600B923 RID: 47395 RVA: 0x00447926 File Offset: 0x00445B26
		public static Half Negate(Half half)
		{
			return -half;
		}

		// Token: 0x0600B924 RID: 47396 RVA: 0x0044792E File Offset: 0x00445B2E
		public static Half Add(Half half1, Half half2)
		{
			return half1 + half2;
		}

		// Token: 0x0600B925 RID: 47397 RVA: 0x00447937 File Offset: 0x00445B37
		public static Half Subtract(Half half1, Half half2)
		{
			return half1 - half2;
		}

		// Token: 0x0600B926 RID: 47398 RVA: 0x00447940 File Offset: 0x00445B40
		public static Half Multiply(Half half1, Half half2)
		{
			return half1 * half2;
		}

		// Token: 0x0600B927 RID: 47399 RVA: 0x00447949 File Offset: 0x00445B49
		public static Half Divide(Half half1, Half half2)
		{
			return half1 / half2;
		}

		// Token: 0x0600B928 RID: 47400 RVA: 0x0012BD11 File Offset: 0x00129F11
		public static Half operator +(Half half)
		{
			return half;
		}

		// Token: 0x0600B929 RID: 47401 RVA: 0x00447952 File Offset: 0x00445B52
		public static Half operator -(Half half)
		{
			return HalfHelper.Negate(half);
		}

		// Token: 0x0600B92A RID: 47402 RVA: 0x0044795A File Offset: 0x00445B5A
		public static Half operator ++(Half half)
		{
			return (Half)(half + 1f);
		}

		// Token: 0x0600B92B RID: 47403 RVA: 0x0044796D File Offset: 0x00445B6D
		public static Half operator --(Half half)
		{
			return (Half)(half - 1f);
		}

		// Token: 0x0600B92C RID: 47404 RVA: 0x00447980 File Offset: 0x00445B80
		public static Half operator +(Half half1, Half half2)
		{
			return (Half)(half1 + half2);
		}

		// Token: 0x0600B92D RID: 47405 RVA: 0x00447996 File Offset: 0x00445B96
		public static Half operator -(Half half1, Half half2)
		{
			return (Half)(half1 - half2);
		}

		// Token: 0x0600B92E RID: 47406 RVA: 0x004479AC File Offset: 0x00445BAC
		public static Half operator *(Half half1, Half half2)
		{
			return (Half)(half1 * half2);
		}

		// Token: 0x0600B92F RID: 47407 RVA: 0x004479C2 File Offset: 0x00445BC2
		public static Half operator /(Half half1, Half half2)
		{
			return (Half)(half1 / half2);
		}

		// Token: 0x0600B930 RID: 47408 RVA: 0x004479D8 File Offset: 0x00445BD8
		public static bool operator ==(Half half1, Half half2)
		{
			return !Half.IsNaN(half1) && half1.value == half2.value;
		}

		// Token: 0x0600B931 RID: 47409 RVA: 0x004479F2 File Offset: 0x00445BF2
		public static bool operator !=(Half half1, Half half2)
		{
			return half1.value != half2.value;
		}

		// Token: 0x0600B932 RID: 47410 RVA: 0x00447A05 File Offset: 0x00445C05
		public static bool operator <(Half half1, Half half2)
		{
			return half1 < half2;
		}

		// Token: 0x0600B933 RID: 47411 RVA: 0x00447A17 File Offset: 0x00445C17
		public static bool operator >(Half half1, Half half2)
		{
			return half1 > half2;
		}

		// Token: 0x0600B934 RID: 47412 RVA: 0x00447A29 File Offset: 0x00445C29
		public static bool operator <=(Half half1, Half half2)
		{
			return half1 == half2 || half1 < half2;
		}

		// Token: 0x0600B935 RID: 47413 RVA: 0x00447A3D File Offset: 0x00445C3D
		public static bool operator >=(Half half1, Half half2)
		{
			return half1 == half2 || half1 > half2;
		}

		// Token: 0x0600B936 RID: 47414 RVA: 0x00447A51 File Offset: 0x00445C51
		public static implicit operator Half(byte value)
		{
			return new Half((float)value);
		}

		// Token: 0x0600B937 RID: 47415 RVA: 0x00447A51 File Offset: 0x00445C51
		public static implicit operator Half(short value)
		{
			return new Half((float)value);
		}

		// Token: 0x0600B938 RID: 47416 RVA: 0x00447A51 File Offset: 0x00445C51
		public static implicit operator Half(char value)
		{
			return new Half((float)value);
		}

		// Token: 0x0600B939 RID: 47417 RVA: 0x00447A51 File Offset: 0x00445C51
		public static implicit operator Half(int value)
		{
			return new Half((float)value);
		}

		// Token: 0x0600B93A RID: 47418 RVA: 0x00447A51 File Offset: 0x00445C51
		public static implicit operator Half(long value)
		{
			return new Half((float)value);
		}

		// Token: 0x0600B93B RID: 47419 RVA: 0x00447A51 File Offset: 0x00445C51
		public static explicit operator Half(float value)
		{
			return new Half(value);
		}

		// Token: 0x0600B93C RID: 47420 RVA: 0x00447A51 File Offset: 0x00445C51
		public static explicit operator Half(double value)
		{
			return new Half((float)value);
		}

		// Token: 0x0600B93D RID: 47421 RVA: 0x00447A5A File Offset: 0x00445C5A
		public static explicit operator Half(decimal value)
		{
			return new Half((float)value);
		}

		// Token: 0x0600B93E RID: 47422 RVA: 0x00447A68 File Offset: 0x00445C68
		public static explicit operator byte(Half value)
		{
			return (byte)value;
		}

		// Token: 0x0600B93F RID: 47423 RVA: 0x00447A72 File Offset: 0x00445C72
		public static explicit operator char(Half value)
		{
			return (char)value;
		}

		// Token: 0x0600B940 RID: 47424 RVA: 0x00447A7C File Offset: 0x00445C7C
		public static explicit operator short(Half value)
		{
			return (short)value;
		}

		// Token: 0x0600B941 RID: 47425 RVA: 0x00447A86 File Offset: 0x00445C86
		public static explicit operator int(Half value)
		{
			return (int)value;
		}

		// Token: 0x0600B942 RID: 47426 RVA: 0x00447A90 File Offset: 0x00445C90
		public static explicit operator long(Half value)
		{
			return (long)value;
		}

		// Token: 0x0600B943 RID: 47427 RVA: 0x00447A9A File Offset: 0x00445C9A
		public static implicit operator float(Half value)
		{
			return HalfHelper.HalfToSingle(value);
		}

		// Token: 0x0600B944 RID: 47428 RVA: 0x00447AA3 File Offset: 0x00445CA3
		public static implicit operator double(Half value)
		{
			return (double)value;
		}

		// Token: 0x0600B945 RID: 47429 RVA: 0x00447AAD File Offset: 0x00445CAD
		public static explicit operator decimal(Half value)
		{
			return (decimal)value;
		}

		// Token: 0x0600B946 RID: 47430 RVA: 0x00447A51 File Offset: 0x00445C51
		public static implicit operator Half(sbyte value)
		{
			return new Half((float)value);
		}

		// Token: 0x0600B947 RID: 47431 RVA: 0x00447A51 File Offset: 0x00445C51
		public static implicit operator Half(ushort value)
		{
			return new Half((float)value);
		}

		// Token: 0x0600B948 RID: 47432 RVA: 0x00447ABB File Offset: 0x00445CBB
		public static implicit operator Half(uint value)
		{
			return new Half(value);
		}

		// Token: 0x0600B949 RID: 47433 RVA: 0x00447ABB File Offset: 0x00445CBB
		public static implicit operator Half(ulong value)
		{
			return new Half(value);
		}

		// Token: 0x0600B94A RID: 47434 RVA: 0x00447AC5 File Offset: 0x00445CC5
		public static explicit operator sbyte(Half value)
		{
			return (sbyte)value;
		}

		// Token: 0x0600B94B RID: 47435 RVA: 0x00447A72 File Offset: 0x00445C72
		public static explicit operator ushort(Half value)
		{
			return (ushort)value;
		}

		// Token: 0x0600B94C RID: 47436 RVA: 0x00447ACF File Offset: 0x00445CCF
		public static explicit operator uint(Half value)
		{
			return (uint)value;
		}

		// Token: 0x0600B94D RID: 47437 RVA: 0x00447AD9 File Offset: 0x00445CD9
		public static explicit operator ulong(Half value)
		{
			return (ulong)value;
		}

		// Token: 0x0600B94E RID: 47438 RVA: 0x00447AE4 File Offset: 0x00445CE4
		public int CompareTo(Half other)
		{
			int num = 0;
			if (this < other)
			{
				num = -1;
			}
			else if (this > other)
			{
				num = 1;
			}
			else if (this != other)
			{
				if (!Half.IsNaN(this))
				{
					num = 1;
				}
				else if (!Half.IsNaN(other))
				{
					num = -1;
				}
			}
			return num;
		}

		// Token: 0x0600B94F RID: 47439 RVA: 0x00447B44 File Offset: 0x00445D44
		public int CompareTo(object obj)
		{
			int num;
			if (obj == null)
			{
				num = 1;
			}
			else
			{
				if (!(obj is Half))
				{
					throw new ArgumentException("Object must be of type Half.");
				}
				num = this.CompareTo((Half)obj);
			}
			return num;
		}

		// Token: 0x0600B950 RID: 47440 RVA: 0x00447B7D File Offset: 0x00445D7D
		public bool Equals(Half other)
		{
			return other == this || (Half.IsNaN(other) && Half.IsNaN(this));
		}

		// Token: 0x0600B951 RID: 47441 RVA: 0x00447BA4 File Offset: 0x00445DA4
		public override bool Equals(object obj)
		{
			bool flag = false;
			if (obj is Half)
			{
				Half half = (Half)obj;
				if (half == this || (Half.IsNaN(half) && Half.IsNaN(this)))
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x0600B952 RID: 47442 RVA: 0x00447BE8 File Offset: 0x00445DE8
		public override int GetHashCode()
		{
			return this.value.GetHashCode();
		}

		// Token: 0x0600B953 RID: 47443 RVA: 0x0004E502 File Offset: 0x0004C702
		public TypeCode GetTypeCode()
		{
			return (TypeCode)255;
		}

		// Token: 0x0600B954 RID: 47444 RVA: 0x00447BF5 File Offset: 0x00445DF5
		public static byte[] GetBytes(Half value)
		{
			return BitConverter.GetBytes(value.value);
		}

		// Token: 0x0600B955 RID: 47445 RVA: 0x00447C02 File Offset: 0x00445E02
		public static ushort GetBits(Half value)
		{
			return value.value;
		}

		// Token: 0x0600B956 RID: 47446 RVA: 0x00447C0A File Offset: 0x00445E0A
		public static Half ToHalf(byte[] value, int startIndex)
		{
			return Half.ToHalf((ushort)BitConverter.ToInt16(value, startIndex));
		}

		// Token: 0x0600B957 RID: 47447 RVA: 0x00447C1C File Offset: 0x00445E1C
		public static Half ToHalf(ushort bits)
		{
			return new Half
			{
				value = bits
			};
		}

		// Token: 0x0600B958 RID: 47448 RVA: 0x00447C3A File Offset: 0x00445E3A
		public static int Sign(Half value)
		{
			if (value < 0)
			{
				return -1;
			}
			if (value > 0)
			{
				return 1;
			}
			if (value != 0)
			{
				throw new ArithmeticException("Function does not accept floating point Not-a-Number values.");
			}
			return 0;
		}

		// Token: 0x0600B959 RID: 47449 RVA: 0x00447C76 File Offset: 0x00445E76
		public static Half Abs(Half value)
		{
			return HalfHelper.Abs(value);
		}

		// Token: 0x0600B95A RID: 47450 RVA: 0x00447C7E File Offset: 0x00445E7E
		public static Half Max(Half value1, Half value2)
		{
			if (!(value1 < value2))
			{
				return value1;
			}
			return value2;
		}

		// Token: 0x0600B95B RID: 47451 RVA: 0x00447C8C File Offset: 0x00445E8C
		public static Half Min(Half value1, Half value2)
		{
			if (!(value1 < value2))
			{
				return value2;
			}
			return value1;
		}

		// Token: 0x0600B95C RID: 47452 RVA: 0x00447C9A File Offset: 0x00445E9A
		public static bool IsNaN(Half half)
		{
			return HalfHelper.IsNaN(half);
		}

		// Token: 0x0600B95D RID: 47453 RVA: 0x00447CA2 File Offset: 0x00445EA2
		public static bool IsInfinity(Half half)
		{
			return HalfHelper.IsInfinity(half);
		}

		// Token: 0x0600B95E RID: 47454 RVA: 0x00447CAA File Offset: 0x00445EAA
		public static bool IsNegativeInfinity(Half half)
		{
			return HalfHelper.IsNegativeInfinity(half);
		}

		// Token: 0x0600B95F RID: 47455 RVA: 0x00447CB2 File Offset: 0x00445EB2
		public static bool IsPositiveInfinity(Half half)
		{
			return HalfHelper.IsPositiveInfinity(half);
		}

		// Token: 0x0600B960 RID: 47456 RVA: 0x00447CBA File Offset: 0x00445EBA
		public static Half Parse(string value)
		{
			return (Half)float.Parse(value, CultureInfo.InvariantCulture);
		}

		// Token: 0x0600B961 RID: 47457 RVA: 0x00447CCC File Offset: 0x00445ECC
		public static Half Parse(string value, IFormatProvider provider)
		{
			return (Half)float.Parse(value, provider);
		}

		// Token: 0x0600B962 RID: 47458 RVA: 0x00447CDA File Offset: 0x00445EDA
		public static Half Parse(string value, NumberStyles style)
		{
			return (Half)float.Parse(value, style, CultureInfo.InvariantCulture);
		}

		// Token: 0x0600B963 RID: 47459 RVA: 0x00447CED File Offset: 0x00445EED
		public static Half Parse(string value, NumberStyles style, IFormatProvider provider)
		{
			return (Half)float.Parse(value, style, provider);
		}

		// Token: 0x0600B964 RID: 47460 RVA: 0x00447CFC File Offset: 0x00445EFC
		public static bool TryParse(string value, out Half result)
		{
			float num;
			if (float.TryParse(value, out num))
			{
				result = (Half)num;
				return true;
			}
			result = default(Half);
			return false;
		}

		// Token: 0x0600B965 RID: 47461 RVA: 0x00447D2C File Offset: 0x00445F2C
		public static bool TryParse(string value, NumberStyles style, IFormatProvider provider, out Half result)
		{
			bool flag = false;
			float num;
			if (float.TryParse(value, style, provider, out num))
			{
				result = (Half)num;
				flag = true;
			}
			else
			{
				result = default(Half);
			}
			return flag;
		}

		// Token: 0x0600B966 RID: 47462 RVA: 0x00447D60 File Offset: 0x00445F60
		public override string ToString()
		{
			return this.ToString(CultureInfo.InvariantCulture);
		}

		// Token: 0x0600B967 RID: 47463 RVA: 0x00447D88 File Offset: 0x00445F88
		public string ToString(IFormatProvider formatProvider)
		{
			return this.ToString(formatProvider);
		}

		// Token: 0x0600B968 RID: 47464 RVA: 0x00447DAC File Offset: 0x00445FAC
		public string ToString(string format)
		{
			return this.ToString(format, CultureInfo.InvariantCulture);
		}

		// Token: 0x0600B969 RID: 47465 RVA: 0x00447DD4 File Offset: 0x00445FD4
		public string ToString(string format, IFormatProvider formatProvider)
		{
			return this.ToString(format, formatProvider);
		}

		// Token: 0x0600B96A RID: 47466 RVA: 0x00447DF7 File Offset: 0x00445FF7
		[PublicizedFrom(EAccessModifier.Private)]
		public float System.IConvertible.ToSingle(IFormatProvider provider)
		{
			return this;
		}

		// Token: 0x0600B96B RID: 47467 RVA: 0x00447E05 File Offset: 0x00446005
		[PublicizedFrom(EAccessModifier.Private)]
		public TypeCode System.IConvertible.GetTypeCode()
		{
			return this.GetTypeCode();
		}

		// Token: 0x0600B96C RID: 47468 RVA: 0x00447E0D File Offset: 0x0044600D
		[PublicizedFrom(EAccessModifier.Private)]
		public bool System.IConvertible.ToBoolean(IFormatProvider provider)
		{
			return Convert.ToBoolean(this);
		}

		// Token: 0x0600B96D RID: 47469 RVA: 0x00447E20 File Offset: 0x00446020
		[PublicizedFrom(EAccessModifier.Private)]
		public byte System.IConvertible.ToByte(IFormatProvider provider)
		{
			return Convert.ToByte(this);
		}

		// Token: 0x0600B96E RID: 47470 RVA: 0x00447E33 File Offset: 0x00446033
		[PublicizedFrom(EAccessModifier.Private)]
		public char System.IConvertible.ToChar(IFormatProvider provider)
		{
			throw new InvalidCastException(string.Format(CultureInfo.CurrentCulture, "Invalid cast from '{0}' to '{1}'.", "Half", "Char"));
		}

		// Token: 0x0600B96F RID: 47471 RVA: 0x00447E53 File Offset: 0x00446053
		[PublicizedFrom(EAccessModifier.Private)]
		public DateTime System.IConvertible.ToDateTime(IFormatProvider provider)
		{
			throw new InvalidCastException(string.Format(CultureInfo.CurrentCulture, "Invalid cast from '{0}' to '{1}'.", "Half", "DateTime"));
		}

		// Token: 0x0600B970 RID: 47472 RVA: 0x00447E73 File Offset: 0x00446073
		[PublicizedFrom(EAccessModifier.Private)]
		public decimal System.IConvertible.ToDecimal(IFormatProvider provider)
		{
			return Convert.ToDecimal(this);
		}

		// Token: 0x0600B971 RID: 47473 RVA: 0x00447E86 File Offset: 0x00446086
		[PublicizedFrom(EAccessModifier.Private)]
		public double System.IConvertible.ToDouble(IFormatProvider provider)
		{
			return Convert.ToDouble(this);
		}

		// Token: 0x0600B972 RID: 47474 RVA: 0x00447E99 File Offset: 0x00446099
		[PublicizedFrom(EAccessModifier.Private)]
		public short System.IConvertible.ToInt16(IFormatProvider provider)
		{
			return Convert.ToInt16(this);
		}

		// Token: 0x0600B973 RID: 47475 RVA: 0x00447EAC File Offset: 0x004460AC
		[PublicizedFrom(EAccessModifier.Private)]
		public int System.IConvertible.ToInt32(IFormatProvider provider)
		{
			return Convert.ToInt32(this);
		}

		// Token: 0x0600B974 RID: 47476 RVA: 0x00447EBF File Offset: 0x004460BF
		[PublicizedFrom(EAccessModifier.Private)]
		public long System.IConvertible.ToInt64(IFormatProvider provider)
		{
			return Convert.ToInt64(this);
		}

		// Token: 0x0600B975 RID: 47477 RVA: 0x00447ED2 File Offset: 0x004460D2
		[PublicizedFrom(EAccessModifier.Private)]
		public sbyte System.IConvertible.ToSByte(IFormatProvider provider)
		{
			return Convert.ToSByte(this);
		}

		// Token: 0x0600B976 RID: 47478 RVA: 0x00447EE5 File Offset: 0x004460E5
		[PublicizedFrom(EAccessModifier.Private)]
		public string System.IConvertible.ToString(IFormatProvider provider)
		{
			return Convert.ToString(this, CultureInfo.InvariantCulture);
		}

		// Token: 0x0600B977 RID: 47479 RVA: 0x00447EFD File Offset: 0x004460FD
		[PublicizedFrom(EAccessModifier.Private)]
		public object System.IConvertible.ToType(Type conversionType, IFormatProvider provider)
		{
			return ((IConvertible)this).ToType(conversionType, provider);
		}

		// Token: 0x0600B978 RID: 47480 RVA: 0x00447F17 File Offset: 0x00446117
		[PublicizedFrom(EAccessModifier.Private)]
		public ushort System.IConvertible.ToUInt16(IFormatProvider provider)
		{
			return Convert.ToUInt16(this);
		}

		// Token: 0x0600B979 RID: 47481 RVA: 0x00447F2A File Offset: 0x0044612A
		[PublicizedFrom(EAccessModifier.Private)]
		public uint System.IConvertible.ToUInt32(IFormatProvider provider)
		{
			return Convert.ToUInt32(this);
		}

		// Token: 0x0600B97A RID: 47482 RVA: 0x00447F3D File Offset: 0x0044613D
		[PublicizedFrom(EAccessModifier.Private)]
		public ulong System.IConvertible.ToUInt64(IFormatProvider provider)
		{
			return Convert.ToUInt64(this);
		}

		// Token: 0x04008A57 RID: 35415
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[PublicizedFrom(EAccessModifier.Internal)]
		[NonSerialized]
		public ushort value;

		// Token: 0x04008A58 RID: 35416
		public static readonly Half Epsilon = Half.ToHalf(1);

		// Token: 0x04008A59 RID: 35417
		public static readonly Half MaxValue = Half.ToHalf(31743);

		// Token: 0x04008A5A RID: 35418
		public static readonly Half MinValue = Half.ToHalf(64511);

		// Token: 0x04008A5B RID: 35419
		public static readonly Half NaN = Half.ToHalf(65024);

		// Token: 0x04008A5C RID: 35420
		public static readonly Half NegativeInfinity = Half.ToHalf(64512);

		// Token: 0x04008A5D RID: 35421
		public static readonly Half PositiveInfinity = Half.ToHalf(31744);
	}
}
