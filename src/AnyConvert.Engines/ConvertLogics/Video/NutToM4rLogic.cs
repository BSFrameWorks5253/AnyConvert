using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NUT → M4R.</summary>
public sealed class NutToM4rLogic : ConversionPairLogicBase
{
    public override string From => "nut";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NUT to M4R";
}
