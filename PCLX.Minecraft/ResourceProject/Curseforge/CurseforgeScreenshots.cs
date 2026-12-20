using System;

namespace PCLX.Interface.Model.ResourceProject.Curseforge;

[Serializable]
public record CurseforgeScreenshots(
    int id,
    int modId,
    string title,
    string description,
    string thumbnailUrl);