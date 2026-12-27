using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Pdf;

/// <summary>Conversion logic script for Blizzard Texture (BLP) → PDF.</summary>
public sealed class BlpToPdfLogic : ConversionPairLogicBase
{
    public override string From => "blp";
    public override string To => "pdf";
    public override FormatCategory Category => FormatCategory.Pdf;
    public override string DisplayName => "Blizzard Texture (BLP) to PDF";
}
