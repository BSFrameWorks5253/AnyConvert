using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Aseprite → PCX.</summary>
public sealed class AsepriteToPcxLogic : ConversionPairLogicBase
{
    public override string From => "aseprite";
    public override string To => "pcx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Aseprite to PCX";
}
