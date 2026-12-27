using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NUT → MOV.</summary>
public sealed class NutToMovLogic : ConversionPairLogicBase
{
    public override string From => "nut";
    public override string To => "mov";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NUT to MOV";
}
