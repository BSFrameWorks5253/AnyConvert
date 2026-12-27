using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for TS → MKA.</summary>
public sealed class TsToMkaLogic : ConversionPairLogicBase
{
    public override string From => "ts";
    public override string To => "mka";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "TS to MKA";
}
