using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M4V → 3GP.</summary>
public sealed class M4vToThreegpLogic : ConversionPairLogicBase
{
    public override string From => "m4v";
    public override string To => "3gp";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M4V to 3GP";
}
