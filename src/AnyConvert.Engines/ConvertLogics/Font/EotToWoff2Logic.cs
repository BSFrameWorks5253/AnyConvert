using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Font;

/// <summary>Conversion logic script for EOT → WOFF2.</summary>
public sealed class EotToWoff2Logic : ConversionPairLogicBase
{
    public override string From => "eot";
    public override string To => "woff2";
    public override FormatCategory Category => FormatCategory.Font;
    public override string DisplayName => "EOT to WOFF2";
}
