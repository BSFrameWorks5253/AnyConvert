using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Font;

/// <summary>Conversion logic script for TTF → EOT.</summary>
public sealed class TtfToEotLogic : ConversionPairLogicBase
{
    public override string From => "ttf";
    public override string To => "eot";
    public override FormatCategory Category => FormatCategory.Font;
    public override string DisplayName => "TTF to EOT";
}
