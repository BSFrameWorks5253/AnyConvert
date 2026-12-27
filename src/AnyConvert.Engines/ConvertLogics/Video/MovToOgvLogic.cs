using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOV → OGV.</summary>
public sealed class MovToOgvLogic : ConversionPairLogicBase
{
    public override string From => "mov";
    public override string To => "ogv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOV to OGV";
}
