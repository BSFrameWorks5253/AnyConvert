using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Blizzard Texture (BLP) → DPX.</summary>
public sealed class BlpToDpxLogic : ConversionPairLogicBase
{
    public override string From => "blp";
    public override string To => "dpx";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Blizzard Texture (BLP) to DPX";
}
