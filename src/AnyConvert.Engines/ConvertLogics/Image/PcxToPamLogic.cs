using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PCX → PAM.</summary>
public sealed class PcxToPamLogic : ConversionPairLogicBase
{
    public override string From => "pcx";
    public override string To => "pam";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PCX to PAM";
}
