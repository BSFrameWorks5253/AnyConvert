using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for STL → PLY.</summary>
public sealed class StlToPlyLogic : ConversionPairLogicBase
{
    public override string From => "stl";
    public override string To => "ply";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "STL to PLY";
}
