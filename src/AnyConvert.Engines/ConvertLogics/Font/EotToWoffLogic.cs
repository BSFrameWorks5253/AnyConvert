using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Font;

/// <summary>Conversion logic script for EOT → WOFF.</summary>
public sealed class EotToWoffLogic : ConversionPairLogicBase
{
    public override string From => "eot";
    public override string To => "woff";
    public override FormatCategory Category => FormatCategory.Font;
    public override string DisplayName => "EOT to WOFF";
}
