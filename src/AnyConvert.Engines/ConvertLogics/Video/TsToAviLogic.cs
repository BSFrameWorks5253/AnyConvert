using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for TS → AVI.</summary>
public sealed class TsToAviLogic : ConversionPairLogicBase
{
    public override string From => "ts";
    public override string To => "avi";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "TS to AVI";
}
