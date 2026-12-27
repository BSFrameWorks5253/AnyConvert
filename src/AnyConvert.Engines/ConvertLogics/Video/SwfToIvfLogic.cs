using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → IVF.</summary>
public sealed class SwfToIvfLogic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "ivf";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to IVF";
}
