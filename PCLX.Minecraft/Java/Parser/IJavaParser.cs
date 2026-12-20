namespace PCLX.Minecraft.Java.Parser;
public interface IJavaParser
{
    JavaInstallation? Parse(string javaExePath);
}
