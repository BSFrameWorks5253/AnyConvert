using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → NUT.</summary>
public sealed class SwfToNutLogic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "nut";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to NUT";
}
