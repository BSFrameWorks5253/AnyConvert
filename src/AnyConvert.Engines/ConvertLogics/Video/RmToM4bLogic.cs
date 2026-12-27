using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for RM → M4B.</summary>
public sealed class RmToM4bLogic : ConversionPairLogicBase
{
    public override string From => "rm";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "RM to M4B";
}
