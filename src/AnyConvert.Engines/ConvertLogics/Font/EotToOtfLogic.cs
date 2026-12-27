using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Font;

/// <summary>Conversion logic script for EOT → OTF.</summary>
public sealed class EotToOtfLogic : ConversionPairLogicBase
{
    public override string From => "eot";
    public override string To => "otf";
    public override FormatCategory Category => FormatCategory.Font;
    public override string DisplayName => "EOT to OTF";
}
