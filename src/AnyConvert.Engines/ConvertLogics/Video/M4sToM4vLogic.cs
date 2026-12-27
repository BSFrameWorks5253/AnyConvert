using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M4S → M4V.</summary>
public sealed class M4sToM4vLogic : ConversionPairLogicBase
{
    public override string From => "m4s";
    public override string To => "m4v";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M4S to M4V";
}
