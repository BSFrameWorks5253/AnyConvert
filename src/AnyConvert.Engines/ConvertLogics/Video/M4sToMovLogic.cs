using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Video;

/// <summary>Conversion logic script for M4S → MOV.</summary>
public sealed class M4sToMovLogic : ConversionPairLogicBase
{
    public override string From => "m4s";
    public override string To => "mov";
    public override FormatCategory Category => FormatCategory.Video;
    public override string DisplayName => "M4S to MOV";
}
