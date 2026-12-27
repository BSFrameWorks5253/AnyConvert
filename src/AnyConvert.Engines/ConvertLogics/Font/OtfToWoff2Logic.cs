using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Font;

/// <summary>Conversion logic script for OTF → WOFF2.</summary>
public sealed class OtfToWoff2Logic : ConversionPairLogicBase
{
    public override string From => "otf";
    public override string To => "woff2";
    public override FormatCategory Category => FormatCategory.Font;
    public override string DisplayName => "OTF to WOFF2";
}
