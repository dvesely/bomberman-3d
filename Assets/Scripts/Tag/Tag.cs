using System.Linq;
using UnityEngine;

public enum TagEnum
{
    Player,
    Ground,
    Bomb,
    Wall,
    //PickBomb,
    //PickAbility,
    PickUp,
    WoodBox,
    ExplodeBox,
    Spawn,
    Untagged,
}

public class Tag
{
    public static void SetTag(GameObject go, TagEnum tag)
    {
        go.tag = GetStringTag(tag);
    }

    public static void SetTag(Component component, TagEnum tag)
    {
        component.tag = GetStringTag(tag);
    }

    public static string GetTags(Component[] components)
    {
        return GetTags(", ", components);
    }

    public static string GetTags(string separator, Component[] components)
    {
        return string.Join(separator, components.Select(x => x.tag).ToArray());
    }

    private static string GetStringTag(TagEnum tag)
    {
        return tag.ToString();
    }
}