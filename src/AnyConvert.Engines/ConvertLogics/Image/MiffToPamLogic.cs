using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for MIFF → PAM.</summary>
public sealed class MiffToPamLogic : ConversionPairLogicBase
{
    public override string From => "miff";
    public override string To => "pam";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "MIFF to PAM";
}
