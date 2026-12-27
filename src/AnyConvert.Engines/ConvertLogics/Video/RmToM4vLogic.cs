using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for RM → M4V.</summary>
public sealed class RmToM4vLogic : ConversionPairLogicBase
{
    public override string From => "rm";
    public override string To => "m4v";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "RM to M4V";
}
