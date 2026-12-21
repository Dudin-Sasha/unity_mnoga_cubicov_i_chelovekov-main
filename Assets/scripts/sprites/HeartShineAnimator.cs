using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class HeartShineAnimator : MonoBehaviour
{
    [SerializeField] private float frameDuration = 0.08f; // скорость пробегания блика
    [SerializeField] private float pauseBetweenShines = 1.8f; // пауза между переливами
    [SerializeField] private bool randomStartOffset = true; // чтобы сердца блестели вразнобой

    private static Sprite[] cachedFrames;

    private SpriteRenderer sr;
    private float timer;
    private int frameIndex;
    private bool isShining;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetCache() => cachedFrames = null;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();

        if (cachedFrames == null || cachedFrames.Length == 0 || cachedFrames[0] == null)
        {
            cachedFrames = new[]
            {
                FromMap(Frame0, Pal),
                FromMap(Frame1, Pal),
                FromMap(Frame2, Pal),
                FromMap(Frame3, Pal)
            };
        }

        sr.sprite = cachedFrames[0];

        if (randomStartOffset)
            timer = Random.Range(0f, pauseBetweenShines);
    }

    private void Update()
    {
        timer -= Time.deltaTime;
        if (timer > 0f) return;

        if (!isShining)
        {
            isShining = true;
            frameIndex = 1;
            sr.sprite = cachedFrames[frameIndex];
            timer = frameDuration;
            return;
        }

        frameIndex++;
        if (frameIndex < cachedFrames.Length)
        {
            sr.sprite = cachedFrames[frameIndex];
            timer = frameDuration;
        }
        else
        {
            isShining = false;
            frameIndex = 0;
            sr.sprite = cachedFrames[0];
            timer = pauseBetweenShines;
        }
    }

    private Sprite FromMap(string[] map, Dictionary<char, Color32> Pal)
    {
        return PixelArt.FromMap(map,Pal);
    }

    private static readonly Dictionary<char, Color32> Pal = new()
    {
        { 'r', new(122, 20, 32, 255) },   // тёмный контур
        { 'R', new(214, 40, 57, 255) },   // основной красный
        { 'P', new(255, 130, 145, 255) }, // розовый отблеск
        { 'W', new(255, 245, 245, 255) }  // яркий белый блик
    };
    private static readonly string[] Frame0 =
    {
        "................",
        "...rrr....rrr...",
        "..rRRRr..rRRRr..",
        ".rRPRRRrrRRRRRr.",
        ".rRRRRRRRRRRRRr.",
        ".rRRRRRRRRRRRRr.",
        "..rRRRRRRRRRRr..",
        "...rRRRRRRRRr...",
        "....rRRRRRRr....",
        ".....rRRRRr.....",
        "......rRRr......",
        ".......rr......."
    };
    private static readonly string[] Frame1 =
    {
        "................",
        "...rrr....rrr...",
        "..rWWPr..rRRRr..",
        ".rWPRRRrrRRRRRr.",
        ".rPRRRRRRRRRRRr.",
        ".rRRRRRRRRRRRRr.",
        "..rRRRRRRRRRRr..",
        "...rRRRRRRRRr...",
        "....rRRRRRRr....",
        ".....rRRRRr.....",
        "......rRRr......",
        ".......rr......."
    };
    private static readonly string[] Frame2 =
    {
        "................",
        "...rrr....rrr...",
        "..rRRRr..rRRRr..",
        ".rRRPWWRrRRRRRr.",
        ".rRRPWWRRRRRRRr.",
        ".rRRPWWRRRRRRRr.",
        "..rRPWWRRRRRr...",
        "...rRRRRRRRRr...",
        "....rRRRRRRr....",
        ".....rRRRRr.....",
        "......rRRr......",
        ".......rr......."
    };
    private static readonly string[] Frame3 =
    {
        "................",
        "...rrr....rrr...",
        "..rRRRr..rRRRr..",
        ".rRPRRRrrRRRRRr.",
        ".rRRRRRRRRPWWRr.",
        ".rRRRRRRRPWWRRr.",
        "..rRRRRRPWWRr...",
        "...rRRRRPWRr....",
        "....rRRRRRr.....",
        ".....rRRRRr.....",
        "......rRRr......",
        ".......rr......."
    };

}