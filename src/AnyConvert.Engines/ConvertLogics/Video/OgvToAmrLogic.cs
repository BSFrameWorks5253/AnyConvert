using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → AMR.</summary>
public sealed class OgvToAmrLogic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "amr";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to AMR";
}
