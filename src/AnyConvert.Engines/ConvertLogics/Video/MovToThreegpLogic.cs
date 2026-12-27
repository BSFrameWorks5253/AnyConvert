using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOV → 3GP.</summary>
public sealed class MovToThreegpLogic : ConversionPairLogicBase
{
    public override string From => "mov";
    public override string To => "3gp";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOV to 3GP";
}
