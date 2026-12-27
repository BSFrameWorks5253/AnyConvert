using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Blizzard Texture (BLP) → Paint.NET (PDN).</summary>
public sealed class BlpToPdnLogic : ConversionPairLogicBase
{
    public override string From => "blp";
    public override string To => "pdn";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Blizzard Texture (BLP) to Paint.NET (PDN)";
}
