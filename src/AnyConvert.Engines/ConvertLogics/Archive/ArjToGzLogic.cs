using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Archive;

/// <summary>Conversion logic script for ARJ → GZ.</summary>
public sealed class ArjToGzLogic : ConversionPairLogicBase
{
    public override string From => "arj";
    public override string To => "gz";
    public override FormatCategory Category => FormatCategory.Archive;
    public override string DisplayName => "ARJ to GZ";
}
