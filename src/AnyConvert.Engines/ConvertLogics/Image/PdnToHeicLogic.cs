using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Paint.NET (PDN) → HEIC.</summary>
public sealed class PdnToHeicLogic : ConversionPairLogicBase
{
    public override string From => "pdn";
    public override string To => "heic";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Paint.NET (PDN) to HEIC";
}
