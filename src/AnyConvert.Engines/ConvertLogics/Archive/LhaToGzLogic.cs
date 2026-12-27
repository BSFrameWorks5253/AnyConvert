using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for LHA → GZ.</summary>
public sealed class LhaToGzLogic : ConversionPairLogicBase
{
    public override string From => "lha";
    public override string To => "gz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "LHA to GZ";
}
