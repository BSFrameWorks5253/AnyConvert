using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Aseprite → PFM.</summary>
public sealed class AsepriteToPfmLogic : ConversionPairLogicBase
{
    public override string From => "aseprite";
    public override string To => "pfm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Aseprite to PFM";
}
