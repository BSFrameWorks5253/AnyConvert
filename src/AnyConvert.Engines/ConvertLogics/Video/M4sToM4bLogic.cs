using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M4S → M4B.</summary>
public sealed class M4sToM4bLogic : ConversionPairLogicBase
{
    public override string From => "m4s";
    public override string To => "m4b";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M4S to M4B";
}
