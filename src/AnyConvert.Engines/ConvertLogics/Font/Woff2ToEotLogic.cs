using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Font;

/// <summary>Conversion logic script for WOFF2 → EOT.</summary>
public sealed class Woff2ToEotLogic : ConversionPairLogicBase
{
    public override string From => "woff2";
    public override string To => "eot";
    public override FormatCategory Category => FormatCategory.Font;
    public override string DisplayName => "WOFF2 to EOT";
}
