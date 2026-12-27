using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Aseprite → CUR.</summary>
public sealed class AsepriteToCurLogic : ConversionPairLogicBase
{
    public override string From => "aseprite";
    public override string To => "cur";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Aseprite to CUR";
}
