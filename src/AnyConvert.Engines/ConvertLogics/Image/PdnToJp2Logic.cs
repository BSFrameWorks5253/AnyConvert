using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Image;

/// <summary>Conversion logic script for Paint.NET (PDN) → JPEG 2000.</summary>
public sealed class PdnToJp2Logic : ConversionPairLogicBase
{
    public override string From => "pdn";
    public override string To => "jp2";
    public override FormatCategory Category => FormatCategory.Image;
    public override string DisplayName => "Paint.NET (PDN) to JPEG 2000";
}
