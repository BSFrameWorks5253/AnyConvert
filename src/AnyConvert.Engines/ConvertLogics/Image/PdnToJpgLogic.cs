using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Paint.NET (PDN) → JPG.</summary>
public sealed class PdnToJpgLogic : ConversionPairLogicBase
{
    public override string From => "pdn";
    public override string To => "jpg";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Paint.NET (PDN) to JPG";
}
