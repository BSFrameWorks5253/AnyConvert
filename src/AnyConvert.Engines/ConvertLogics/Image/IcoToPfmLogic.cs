using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for ICO → PFM.</summary>
public sealed class IcoToPfmLogic : ConversionPairLogicBase
{
    public override string From => "ico";
    public override string To => "pfm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "ICO to PFM";
}
