using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for DV → M4V.</summary>
public sealed class DvToM4vLogic : ConversionPairLogicBase
{
    public override string From => "dv";
    public override string To => "m4v";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "DV to M4V";
}
