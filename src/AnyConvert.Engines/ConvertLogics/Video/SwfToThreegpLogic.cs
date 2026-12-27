using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for SWF → 3GP.</summary>
public sealed class SwfToThreegpLogic : ConversionPairLogicBase
{
    public override string From => "swf";
    public override string To => "3gp";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "SWF to 3GP";
}
