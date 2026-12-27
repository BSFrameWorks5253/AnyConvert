using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for HEIC → PFM.</summary>
public sealed class HeicToPfmLogic : ConversionPairLogicBase
{
    public override string From => "heic";
    public override string To => "pfm";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "HEIC to PFM";
}
