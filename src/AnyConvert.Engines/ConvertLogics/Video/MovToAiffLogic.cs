using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOV → AIFF.</summary>
public sealed class MovToAiffLogic : ConversionPairLogicBase
{
    public override string From => "mov";
    public override string To => "aiff";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOV to AIFF";
}
