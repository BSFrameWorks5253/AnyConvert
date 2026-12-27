using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → OGV.</summary>
public sealed class SwfToOgvLogic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "ogv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to OGV";
}
