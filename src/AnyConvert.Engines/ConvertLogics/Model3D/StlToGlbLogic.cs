using AnyConvert.Core.Formats;

namespace AnyConvert.Engines.ConvertLogics.Model3D;

/// <summary>Conversion logic script for STL → GLB.</summary>
public sealed class StlToGlbLogic : ConversionPairLogicBase
{
    public override string From => "stl";
    public override string To => "glb";
    public override FormatCategory Category => FormatCategory.Model3D;
    public override string DisplayName => "STL to GLB";
}
