using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for NOV → M4R.</summary>
public sealed class NovToM4rLogic : ConversionPairLogicBase
{
    public override string From => "nov";
    public override string To => "m4r";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "NOV to M4R";
}
