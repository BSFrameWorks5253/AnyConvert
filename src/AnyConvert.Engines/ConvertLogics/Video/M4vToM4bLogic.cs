using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M4V → M4B.</summary>
public sealed class M4vToM4bLogic : ConversionPairLogicBase
{
    public override string From => "m4v";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M4V to M4B";
}
