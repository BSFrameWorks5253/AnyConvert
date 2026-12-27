using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Font;

/// <summary>Conversion logic script for OTF → EOT.</summary>
public sealed class OtfToEotLogic : ConversionPairLogicBase
{
    public override string From => "otf";
    public override string To => "eot";
    public override FormatCategory Category => FormatCategory.Font;
    public override string DisplayName => "OTF to EOT";
}
