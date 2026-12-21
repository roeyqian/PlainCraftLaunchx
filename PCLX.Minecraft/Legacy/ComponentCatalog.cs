namespace PCL;

public static class ComponentCatalog
{
    public static ModLoader.LoaderTask<int, List<ModComp.CompFile>> dlFabricApiLoader = new("Fabric API List Loader",
        task => task.output = ModComp.CompFilesGet("fabric-api", false));
    public static ModLoader.LoaderTask<int, List<ModComp.CompFile>> dlOptiFabricLoader =
        new("OptiFabric List Loader", task => task.output = ModComp.CompFilesGet("322385", true));
    public static ModLoader.LoaderTask<int, List<ModComp.CompFile>> dlLegacyFabricApiLoader =
        new("Legacy Fabric API List Loader", task => task.output = ModComp.CompFilesGet("legacy-fabric-api", false));
}
