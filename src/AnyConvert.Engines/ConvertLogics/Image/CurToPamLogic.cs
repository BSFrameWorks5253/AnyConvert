using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for CUR → PAM.</summary>
public sealed class CurToPamLogic : ConversionPairLogicBase
{
    public override string From => "cur";
    public override string To => "pam";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "CUR to PAM";
}
