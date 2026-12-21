using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PixelArt : MonoBehaviour
{
    public enum ArtType { Floor, Tile, Heart, Rock, Player }

    [SerializeField] private ArtType artType;

    // Кэш: один спрайт на каждый тип, чтобы 100 тайлов пола не тратили лишнюю память
    private static readonly Dictionary<ArtType, Sprite> Cache = new();

    private void Awake()
    {
        if (!Cache.TryGetValue(artType, out Sprite sprite) || sprite == null)
        {
            sprite = CreateSprite(artType);
            Cache[artType] = sprite;
        }

        if (TryGetComponent(out SpriteRenderer sr)) sr.sprite = sprite;
        if (TryGetComponent(out Image img)) img.sprite = sprite;
    }

    private Sprite CreateSprite(ArtType type)
    {
        return type switch
        {
            ArtType.Floor => MakeFloor(),
            ArtType.Tile => MakeTile(),
            ArtType.Heart => FromMap(HeartMap, HeartPal),
            ArtType.Rock => FromMap(RockMap, RockPal),
            ArtType.Player => FromMap(PlayerMap, PlayerPal),
            _ => null
        };
    }

    // Простой серый пол 16x16 с лёгкой рамкой плитки
    private Sprite MakeFloor()
    {
        var tex = new Texture2D(16, 16, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
        Color32 baseGray = new(135, 138, 145, 255);
        Color32 borderGray = new(115, 118, 125, 255);

        for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++)
                tex.SetPixel(x, y, (x == 15 || y == 0) ? borderGray : baseGray);

        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 16);
    }

    private Sprite MakeTile()
    {
        var tex = new Texture2D(16, 16, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };
        Color32 b = new(107, 86, 76, 255), d = new(82, 65, 58, 255), l = new(126, 104, 92, 255);

        for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++)
            {
                Color32 c = (x == 15 || y == 0) ? d : b;
                if ((x == 4 && y == 11) || (x == 10 && y == 6) || (x == 7 && y == 3)) c = l;
                tex.SetPixel(x, y, c);
            }

        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 16);
    }

    private Sprite FromMap(string[] map, Dictionary<char, Color32> pal)
    {
        int h = map.Length, w = map[0].Length;
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point };

        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                tex.SetPixel(x, h - 1 - y, pal.GetValueOrDefault(map[y][x], new Color32(0, 0, 0, 0)));

        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 16);
    }

    private static readonly Dictionary<char, Color32> HeartPal = new()
    {
        { 'r', new(122, 20, 32, 255) }, { 'R', new(214, 40, 57, 255) }, { 'W', new(255, 150, 160, 255) }
    };
    private static readonly string[] HeartMap =
    {
        "................",
        "................",
        "..rrrrr..rrrrr..",
        ".rRWRRRrrRRRRRr.",
        ".rRRRRRRRRRRRRr.",
        ".rRRRRRRRRRRRRr.",
        "..rRRRRRRRRRRr..",
        "...rRRRRRRRRr...",
        "....rRRRRRRr....",
        ".....rrRRrr.....",
        ".......rr.......",
        "................"
    };

    private static readonly Dictionary<char, Color32> RockPal = new()
    {
        { 'o', new(150, 138, 120, 255) }, 
        { 'W', new(238, 232, 214, 255) }, 
        { 'S', new(196, 186, 164, 255) }
    };
    private static readonly string[] RockMap =
    {
        "................",
        "......oooo......",
        ".....oWWWWo.....",
        "...oWWWWWWWWo...",
        "..oWWWWWWWWWWo..",
        ".oWWWWWWWWWWWWo.",
        "oSWWWWWWWWWWWWSo",
        "..oSSWWWWWWSSo..",
        "...oSSSSSSSSo...",
        "....oooooooo....",
        "................"
    };

    private static readonly Dictionary<char, Color32> PlayerPal = new()
    {
        { 'h', new(235, 235, 235, 255) }, 
        { 'f', new(240, 200, 170, 255) }, 
        { 'k', new(30, 30, 30, 255) },
        { 'r', new(190, 40, 50, 255) }, 
        { 'w', new(245, 245, 245, 255) }, 
        { 'R', new(210, 40, 50, 255) },
        { 'b', new(60, 60, 70, 255) }
    };
    private static readonly string[] PlayerMap =
    {
        ".....hhhhhh.....",
        "....hhhhhhhh....",
        "....hffffffh....",
        "....hfkffkfh....",
        "....hffffffh....",
        ".....ffffff.....",
        "...rrwwwwwwrr...",
        "...rwwwwwwwwr...",
        "...rwwRRwwwwr...",
        "...rwwRRwwwwr...",
        "...rwwwwwwwwr...",
        "....wwwwwwww....",
        ".....bb..bb.....",
        ".....bb..bb....."
    };
}
