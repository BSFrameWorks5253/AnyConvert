using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for RM → AVI.</summary>
public sealed class RmToAviLogic : ConversionPairLogicBase
{
    public override string From => "rm";
    public override string To => "avi";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "RM to AVI";
}
