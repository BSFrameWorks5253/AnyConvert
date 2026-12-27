using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for SRTM elevation tile → PAM.</summary>
public sealed class HgtToPamLogic : ConversionPairLogicBase
{
    public override string From => "hgt";
    public override string To => "pam";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "SRTM elevation tile to PAM";
}
