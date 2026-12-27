using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → M4V.</summary>
public sealed class SwfToM4vLogic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "m4v";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to M4V";
}
