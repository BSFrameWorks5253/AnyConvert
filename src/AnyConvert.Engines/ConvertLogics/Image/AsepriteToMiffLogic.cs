using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Aseprite → MIFF.</summary>
public sealed class AsepriteToMiffLogic : ConversionPairLogicBase
{
    public override string From => "aseprite";
    public override string To => "miff";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Aseprite to MIFF";
}
