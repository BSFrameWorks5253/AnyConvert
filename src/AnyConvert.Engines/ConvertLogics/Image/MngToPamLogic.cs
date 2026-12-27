using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MNG → PAM.</summary>
public sealed class MngToPamLogic : ConversionPairLogicBase
{
    public override string From => "mng";
    public override string To => "pam";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MNG to PAM";
}
