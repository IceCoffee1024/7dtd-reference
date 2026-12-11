using System;
using System.Xml.Linq;

// Token: 0x0200071B RID: 1819
public class MinEventActionSoundBase : MinEventActionTargetedBase
{
	// Token: 0x06003774 RID: 14196 RVA: 0x0016D0DC File Offset: 0x0016B2DC
	public override bool ParseXmlAttribute(XAttribute _attribute)
	{
		bool flag = base.ParseXmlAttribute(_attribute);
		if (!flag)
		{
			string localName = _attribute.Name.LocalName;
			uint num = <PrivateImplementationDetails>.ComputeStringHash(localName);
			if (num <= 1866706639U)
			{
				if (num != 235771284U)
				{
					if (num != 681419758U)
					{
						if (num != 1866706639U)
						{
							return flag;
						}
						if (!(localName == "silent_on_equip"))
						{
							return flag;
						}
						this.silentOnEquip = StringParsers.ParseBool(_attribute.Value, 0, -1, true);
						return true;
					}
					else
					{
						if (!(localName == "toggle_dms"))
						{
							return flag;
						}
						this.toggleDMS = StringParsers.ParseBool(_attribute.Value, 0, -1, true);
						return true;
					}
				}
				else if (!(localName == "sound"))
				{
					return flag;
				}
			}
			else if (num <= 2660347774U)
			{
				if (num != 1956785724U)
				{
					if (num != 2660347774U)
					{
						return flag;
					}
					if (!(localName == "play_in_head"))
					{
						return flag;
					}
					this.localPlayerOnly = StringParsers.ParseBool(_attribute.Value, 0, -1, true);
					return true;
				}
				else
				{
					if (!(localName == "play_at_self"))
					{
						return flag;
					}
					this.playAtSelf = StringParsers.ParseBool(_attribute.Value, 0, -1, true);
					return true;
				}
			}
			else if (num != 2992025991U)
			{
				if (num != 3723446379U)
				{
					return flag;
				}
				if (!(localName == "loop"))
				{
					return flag;
				}
				this.loop = StringParsers.ParseBool(_attribute.Value, 0, -1, true);
				return true;
			}
			else if (!(localName == "soundGroup"))
			{
				return flag;
			}
			this.soundGroup = _attribute.Value.Trim();
			return true;
		}
		return flag;
	}

	// Token: 0x06003775 RID: 14197 RVA: 0x0016D268 File Offset: 0x0016B468
	[PublicizedFrom(EAccessModifier.Protected)]
	public string GetSoundGroupForTarget()
	{
		int num = this.soundGroup.IndexOfAny(MinEventActionSoundBase.convertChars);
		if (num < 0)
		{
			return this.soundGroup;
		}
		if (this.soundGroup[num] == '#')
		{
			return this.soundGroup.Replace("#", this.targets[0].IsMale ? "1" : "2");
		}
		return this.soundGroup.Replace("$", this.targets[0].IsMale ? "Male" : "Female");
	}

	// Token: 0x04002CA1 RID: 11425
	[PublicizedFrom(EAccessModifier.Protected)]
	public string soundGroup;

	// Token: 0x04002CA2 RID: 11426
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool localPlayerOnly;

	// Token: 0x04002CA3 RID: 11427
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool loop;

	// Token: 0x04002CA4 RID: 11428
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool toggleDMS;

	// Token: 0x04002CA5 RID: 11429
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool playAtSelf;

	// Token: 0x04002CA6 RID: 11430
	[PublicizedFrom(EAccessModifier.Protected)]
	public bool silentOnEquip;

	// Token: 0x04002CA7 RID: 11431
	[PublicizedFrom(EAccessModifier.Private)]
	public static char[] convertChars = new char[] { '#', '$' };
}
