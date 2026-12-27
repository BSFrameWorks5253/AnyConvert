using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Font;

/// <summary>Conversion logic script for FON → EOT.</summary>
public sealed class FonToEotLogic : ConversionPairLogicBase
{
    public override string From => "fon";
    public override string To => "eot";
    public override FormatCategory Category => FormatCategory.Font;
    public override string DisplayName => "FON to EOT";
}
