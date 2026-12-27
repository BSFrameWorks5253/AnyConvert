using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for OGV → MOV.</summary>
public sealed class OgvToMovLogic : ConversionPairLogicBase
{
    public override string From => "ogv";
    public override string To => "mov";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "OGV to MOV";
}
