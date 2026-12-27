using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M4V → AVI.</summary>
public sealed class M4vToAviLogic : ConversionPairLogicBase
{
    public override string From => "m4v";
    public override string To => "avi";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M4V to AVI";
}
