using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for 7Z → XZ.</summary>
public sealed class SevenzToXzLogic : ConversionPairLogicBase
{
    public override string From => "7z";
    public override string To => "xz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "7Z to XZ";
}
