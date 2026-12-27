using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for PFM → XPM.</summary>
public sealed class PfmToXpmLogic : ConversionPairLogicBase
{
    public override string From => "pfm";
    public override string To => "xpm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "PFM to XPM";
}
