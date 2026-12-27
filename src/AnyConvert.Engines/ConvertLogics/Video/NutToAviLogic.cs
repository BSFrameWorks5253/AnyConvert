using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NUT → AVI.</summary>
public sealed class NutToAviLogic : ConversionPairLogicBase
{
    public override string From => "nut";
    public override string To => "avi";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NUT to AVI";
}
