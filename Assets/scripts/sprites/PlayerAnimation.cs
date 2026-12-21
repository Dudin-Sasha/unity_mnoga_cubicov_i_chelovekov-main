using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class PlayerAnimator : MonoBehaviour
{
    [SerializeField] private float frameRate = 6f; // кадров в секунду при ходьбе

    private SpriteRenderer sr;
    private Sprite[] idleSprites;
    private Sprite[] walkSprites;
    private float timer;
    private int frameIndex;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        idleSprites = new[] {FromMap(IdleMap1, Pal), FromMap(IdleMap2, Pal)};
        walkSprites = new[] { FromMap(WalkMap1, Pal), FromMap(WalkMap2, Pal) };
        sr.sprite = idleSprites[0];
    }

    // Вызывайте из скрипта движения или передавайте вектор скорости
    public void UpdateAnimation(Vector2 moveInput)
    {
        
        if (moveInput.x != 0)
            sr.flipX = moveInput.x < 0;

        if (moveInput.sqrMagnitude < 0.01f)
        {
            sr.sprite = 
            sr.sprite = idleSprites[0];
            frameIndex = 0;
            timer = 0f;
            return;
        }
        timer += Time.deltaTime;
        if (timer >= 1f / frameRate)
        {
            timer = 0f;
            frameIndex = (frameIndex + 1) % walkSprites.Length;
            sr.sprite = walkSprites[frameIndex];
        }
    }

    private Sprite FromMap(string[] map, Dictionary<char, Color32> Pal)
    {
        return PixelArt.FromMap(map,Pal);
    }

    private static readonly Dictionary<char, Color32> Pal = new()
    {
        { 'h', new(235, 235, 235, 255) }, { 'f', new(240, 200, 170, 255) }, { 'k', new(30, 30, 30, 255) },
        { 'r', new(190, 40, 50, 255) }, { 'w', new(245, 245, 245, 255) }, { 'R', new(210, 40, 50, 255) },
        { 'b', new(60, 60, 70, 255) }
    };

    private static readonly string[] IdleMap1 =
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
        private static readonly string[] IdleMap2 =
    {
        ".....hhhhhh.....",
        "....hhhhhhhh....",
        "....hffffffh....",
        "....hffffffh....",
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

    // Шаг 1: левая нога выше, правая рука чуть вперёд
    private static readonly string[] WalkMap1 =
    {
        ".....hhhhhh.....",
        "....hhhhhhhh....",
        "....hffffffh....",
        "....hfkffkfh....",
        "....hffffffh....",
        ".....ffffff.....",
        "....rwwwwwwrr...",
        "...rrwwwwwwwwr..",
        "...rwwRRwwwwr...",
        "...rwwRRwwwwr...",
        "....wwwwwwww....",
        "....wwwwwwww....",
        "....bb....bb....",
        "..........bb...."
    };

    // Шаг 2: правая нога выше, левая рука чуть вперёд
    private static readonly string[] WalkMap2 =
    {
        ".....hhhhhh.....",
        "....hhhhhhhh....",
        "....hffffffh....",
        "....hfkffkfh....",
        "....hffffffh....",
        ".....ffffff.....",
        "...rrwwwwwwr....",
        "..rwwwwwwwwrr...",
        "...rwwRRwwwwr...",
        "...rwwRRwwwwr...",
        "....wwwwwwww....",
        "....wwwwwwww....",
        "....bb....bb....",
        "....bb.........."
    };
}
