using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for 3GP → MOV.</summary>
public sealed class ThreegpToMovLogic : ConversionPairLogicBase
{
    public override string From => "3gp";
    public override string To => "mov";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "3GP to MOV";
}
