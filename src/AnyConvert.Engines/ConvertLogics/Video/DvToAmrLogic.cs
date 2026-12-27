using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → AMR.</summary>
public sealed class DvToAmrLogic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to AMR";
}
