using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → TTA.</summary>
public sealed class SwfToTtaLogic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "tta";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to TTA";
}
