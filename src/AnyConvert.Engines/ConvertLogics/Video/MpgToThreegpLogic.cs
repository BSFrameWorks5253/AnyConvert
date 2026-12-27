using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MPEG → 3GP.</summary>
public sealed class MpgToThreegpLogic : ConversionPairLogicBase
{
    public override string From => "mpg";
    public override string To => "3gp";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MPEG to 3GP";
}
