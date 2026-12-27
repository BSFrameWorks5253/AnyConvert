using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → AVI.</summary>
public sealed class SwfToAviLogic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "avi";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to AVI";
}
