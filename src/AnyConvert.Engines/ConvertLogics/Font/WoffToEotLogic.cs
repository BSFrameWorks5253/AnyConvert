using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Font;

/// <summary>Conversion logic script for WOFF → EOT.</summary>
public sealed class WoffToEotLogic : ConversionPairLogicBase
{
    public override string From => "woff";
    public override string To => "eot";
    public override FormatCategory Category => FormatCategory.Font;
    public override string DisplayName => "WOFF to EOT";
}
