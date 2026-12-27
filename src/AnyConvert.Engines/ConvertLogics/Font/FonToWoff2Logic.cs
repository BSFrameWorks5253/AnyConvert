using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Font;

/// <summary>Conversion logic script for FON → WOFF2.</summary>
public sealed class FonToWoff2Logic : ConversionPairLogicBase
{
    public override string From => "fon";
    public override string To => "woff2";
    public override FormatCategory Category => FormatCategory.Font;
    public override string DisplayName => "FON to WOFF2";
}
