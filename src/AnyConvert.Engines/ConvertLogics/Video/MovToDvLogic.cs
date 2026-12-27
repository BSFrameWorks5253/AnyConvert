using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for MOV → DV.</summary>
public sealed class MovToDvLogic : ConversionPairLogicBase
{
    public override string From => "mov";
    public override string To => "dv";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "MOV to DV";
}
