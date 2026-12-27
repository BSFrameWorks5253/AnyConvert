using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M2TS → AMR.</summary>
public sealed class M2tsToAmrLogic : ConversionPairLogicBase
{
    public override string From => "m2ts";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M2TS to AMR";
}
