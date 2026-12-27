using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for RM → NUT.</summary>
public sealed class RmToNutLogic : ConversionPairLogicBase
{
    public override string From => "rm";
    public override string To => "nut";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "RM to NUT";
}
