using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Font;

/// <summary>Conversion logic script for TTC → EOT.</summary>
public sealed class TtcToEotLogic : ConversionPairLogicBase
{
    public override string From => "ttc";
    public override string To => "eot";
    public override FormatCategory Category => FormatCategory.Font;
    public override string DisplayName => "TTC to EOT";
}
