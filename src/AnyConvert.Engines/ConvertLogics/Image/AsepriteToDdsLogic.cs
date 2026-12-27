using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Aseprite → DDS.</summary>
public sealed class AsepriteToDdsLogic : ConversionPairLogicBase
{
    public override string From => "aseprite";
    public override string To => "dds";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Aseprite to DDS";
}
