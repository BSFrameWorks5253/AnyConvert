using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Font;

/// <summary>Conversion logic script for WOFF2 → OTF.</summary>
public sealed class Woff2ToOtfLogic : ConversionPairLogicBase
{
    public override string From => "woff2";
    public override string To => "otf";
    public override FormatCategory Category => FormatCategory.Font;
    public override string DisplayName => "WOFF2 to OTF";
}
