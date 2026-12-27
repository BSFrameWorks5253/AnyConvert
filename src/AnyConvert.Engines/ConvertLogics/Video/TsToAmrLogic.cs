using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for TS → AMR.</summary>
public sealed class TsToAmrLogic : ConversionPairLogicBase
{
    public override string From => "ts";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "TS to AMR";
}
