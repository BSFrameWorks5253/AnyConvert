using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NUT → M4B.</summary>
public sealed class NutToM4bLogic : ConversionPairLogicBase
{
    public override string From => "nut";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NUT to M4B";
}
