using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for FLIC → AMR.</summary>
public sealed class FlcToAmrLogic : ConversionPairLogicBase
{
    public override string From => "flc";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "FLIC to AMR";
}
