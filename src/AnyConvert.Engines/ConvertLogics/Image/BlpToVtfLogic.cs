using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Blizzard Texture (BLP) → Valve Texture (VTF).</summary>
public sealed class BlpToVtfLogic : ConversionPairLogicBase
{
    public override string From => "blp";
    public override string To => "vtf";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Blizzard Texture (BLP) to Valve Texture (VTF)";
}
