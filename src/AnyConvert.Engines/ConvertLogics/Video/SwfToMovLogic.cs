using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → MOV.</summary>
public sealed class SwfToMovLogic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "mov";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to MOV";
}
