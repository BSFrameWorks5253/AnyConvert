using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for OpenRaster → PAM.</summary>
public sealed class OraToPamLogic : ConversionPairLogicBase
{
    public override string From => "ora";
    public override string To => "pam";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "OpenRaster to PAM";
}
