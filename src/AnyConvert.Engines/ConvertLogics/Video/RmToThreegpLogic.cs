using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for RM → 3GP.</summary>
public sealed class RmToThreegpLogic : ConversionPairLogicBase
{
    public override string From => "rm";
    public override string To => "3gp";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "RM to 3GP";
}
