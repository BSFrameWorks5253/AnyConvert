using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Aseprite → DPX.</summary>
public sealed class AsepriteToDpxLogic : ConversionPairLogicBase
{
    public override string From => "aseprite";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Aseprite to DPX";
}
