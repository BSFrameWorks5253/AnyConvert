using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Font;

/// <summary>Conversion logic script for TTC → OTF.</summary>
public sealed class TtcToOtfLogic : ConversionPairLogicBase
{
    public override string From => "ttc";
    public override string To => "otf";
    public override FormatCategory Category => FormatCategory.Font;
    public override string DisplayName => "TTC to OTF";
}
