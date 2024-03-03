using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;
using UnityEngine.Tilemaps;

public class FootstepAudio : MonoBehaviour
{
    
    public AudioSource audioSource; // 分配一个AudioSource组件
    public float soundVolume = 1.0f; // 音量
    public AudioClip[] woodClips; // 木地的音效数组
    public AudioClip[] sandClips; // 沙地的音效数组
    public AudioClip[] stoneClips; // 石地的音效数组
    public AudioClip[] gravelClips; // 碎石地的音效数组
    public AudioClip[] grassClips; // 草地的音效数组
    
    public List<string> whiteListTags = new List<string>(); // 白名单标签列表
    public LayerMask groundLayerMask; // 地面层的LayerMask

    // Detction
    public Tilemap tilemapMain; // 指向你的Tilemap组件
    public Tilemap tilemapTexture;// 指向你的Tilemap组件
    public Tilemap tilemapBank; // 指向你的Tilemap组件
    public Tilemap tilemapBar; // 指向你的Tilemap组件
    public List<string> allTileTagsUnderNpc;
    public string tileTagUnderNpcMain;
    public string tileTagUnderNpcTexture;
    public string tileTagUnderNpcBank;
    public string tileTagUnderNpcBar;
    
    private Dictionary<Vector3Int, string> tileTagsMain = new Dictionary<Vector3Int, string>();
    private Dictionary<Vector3Int, string> tileTagsTexture = new Dictionary<Vector3Int, string>();
    private Dictionary<Vector3Int, string> tileTagsBank = new Dictionary<Vector3Int, string>();
    private Dictionary<Vector3Int, string> tileTagsBar = new Dictionary<Vector3Int, string>();
    
    
    private void Start()
    {
        // detect
        FillTileTagsDictionary(tilemapMain, tileTagsMain);
        FillTileTagsDictionary(tilemapTexture, tileTagsTexture);
        FillTileTagsDictionary(tilemapBank, tileTagsBank);
        FillTileTagsDictionary(tilemapBar, tileTagsBar);
        
        whiteListTags.Add("wood_floor");
        whiteListTags.Add("sand_floor");
        whiteListTags.Add("stone_floor");
        whiteListTags.Add("gravel_floor");
        whiteListTags.Add("grass_floor");
        
        groundLayerMask = LayerMask.GetMask("ground");
        // 在同一个组件中搜寻AudioSource组件
        audioSource = GetComponent<AudioSource>();
    }

    // 被动画事件调用的函数
    public void PlayFootstepSound()
    {
        // 检测当前表面，获得一个标签的list
        List<string> currentSurfaceList = getTilesUnderNpc();
        // 播放对应的音效
        audioSource.volume = soundVolume;
        foreach (var sound_name in currentSurfaceList)
        {
            // 如果当前表面的标签在白名单中
            if (whiteListTags.Contains(sound_name))
            {
                // 根据标签播放对应的音效
                switch (sound_name)
                {
                    case "wood_floor":
                        audioSource.PlayOneShot(woodClips[Random.Range(0, woodClips.Length)]);
                        break;
                    case "sand_floor":
                        audioSource.PlayOneShot(sandClips[Random.Range(0, sandClips.Length)]);
                        break;
                    case "stone_floor":
                        audioSource.PlayOneShot(stoneClips[Random.Range(0, stoneClips.Length)]);
                        break;
                    case "gravel_floor":
                        audioSource.PlayOneShot(gravelClips[Random.Range(0, gravelClips.Length)]);
                        break;
                    case "grass_floor":
                        audioSource.PlayOneShot(grassClips[Random.Range(0, grassClips.Length)]);
                        break;
                }
            }
            
        }
        
    }
    
    
    
    
    void FillTileTagsDictionary(Tilemap tilemap, Dictionary<Vector3Int,string> tileTags)
    {
        tilemap.CompressBounds();
        BoundsInt bounds = tilemap.cellBounds;
        TileBase[] allTiles = tilemap.GetTilesBlock(bounds);

        for (int y = 0; y < bounds.size.y; y++)
        {
            for (int x = 0; x < bounds.size.x; x++)
            {
                TileBase tile = allTiles[x + y * bounds.size.x];
                if (tile != null)
                {
                    // 这里添加逻辑来决定标签，例如基于Tile的名称
                    string tag = DetermineTileTag(tile);
                    Vector3Int localPosition = new Vector3Int(x + bounds.x, y + bounds.y, 0);
                    tileTags[localPosition] = tag;
                }
            }
        }
    }

    string DetermineTileTag(TileBase tile)
    {
        //这里简单地根据Tile的名称分配标签
        // 下面非注释部分为GPT生成，里面注释的部分是手动校对图片名得出的。
        
      //   // ground_开头 + tile的数字 0-6, 11-21,30-47,56-67,79-82,84-91,106-109,128,129 都是沙子地面,tag为sand_floor
      //   if tile.name in ["ground_0","ground_1","ground_2","ground_3","ground_4","ground_5","ground_6",
      //                   "ground_11","ground_12","ground_13","ground_14","ground_15","ground_16","ground_17","ground_18","ground_19","ground_20","ground_21",
      //                       "ground_30","ground_31","ground_32","ground_33","ground_34","ground_35","ground_36","ground_37","ground_38","ground_39","ground_40","ground_41","ground_42","ground_43","ground_44","ground_45","ground_46","ground_47",
      //                           "ground_56","ground_57","ground_58","ground_59","ground_60","ground_61","ground_62","ground_63","ground_64","ground_65","ground_66","ground_67",
      //                               "ground_79","ground_80","ground_81","ground_82",
      //                                   "ground_84","ground_85","ground_86","ground_87","ground_88","ground_89","ground_90","ground_91",
      //                                       "ground_106","ground_107","ground_108","ground_109",
      //                                           "ground_128","ground_129"]
      //   // ground_开头+ tile的数字 7-10,22-29,48-55,69-72,96-98 都为草地面，tag为grass_floor
      //   else if tile.name in ["ground_7","ground_8","ground_9","ground_10",
      //                       "ground_22","ground_23","ground_24","ground_25","ground_26","ground_27","ground_28","ground_29",
      //                           "ground_48","ground_49","ground_50","ground_51","ground_52","ground_53","ground_54","ground_55",
      //                               "ground_69","ground_70","ground_71","ground_72",
      //                                   "ground_96","ground_97","ground_98"]
      
      // // Museum_开头的 都是石头地面,tag为stone_floor
      //
      
      // // 小草： rock_开头 + 数字 0,1，10，11，17-18，39-42，48-52，
           //   小草： rock_auto开头 + 数字 0，1，8-10，30-39. tag为grass_floor
      
      // // //碎石： rock_开头 + 数字 2-6，12-16，19-34
      // // 碎石： rock_auto开头 + 数字 11-25. tag为gravel_floor
      
      // // 小碎木: rock_开头 + 数字 36，37，
      // // 小碎木: rock_auto开头 + 数字 27,28。tag为wood_floor
            
            
      // // 木头地板： Room_builder开头。tag为wood_floor
        
        
        // 根据Tile的属性或名称来返回一个标签
       string name = tile.name;

    // 沙子地面
    var sandNumbers = new HashSet<int> { 0, 1, 2, 3, 4, 5, 6, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 30, 31, 32, 33, 34, 35, 36, 37, 38, 39, 40, 41, 42, 43, 44, 45, 46, 47, 56, 57, 58, 59, 60, 61, 62, 63, 64, 65, 66, 67, 79, 80, 81, 82, 84, 85, 86, 87, 88, 89, 90, 91, 106, 107, 108, 109, 128, 129 };
    // 草地面
    var grassNumbers = new HashSet<int> { 7, 8, 9, 10, 22, 23, 24, 25, 26, 27, 28, 29, 48, 49, 50, 51, 52, 53, 54, 55, 69, 70, 71, 72, 96, 97, 98 };
    // 碎石
    var gravelNumbers = new HashSet<int> { 2, 3, 4, 5, 6, 12, 13, 14, 15, 16, 19, 20, 21, 22, 23, 24, 25, 26, 27, 28, 29, 30, 31, 32, 33, 34 };
    // 小碎木
    var woodNumbers = new HashSet<int> { 36, 37 };

    if (name.StartsWith("ground_"))
    {
        int number = int.Parse(name.Substring("ground_".Length));
        if (sandNumbers.Contains(number))
        {
            return "sand_floor";
        }
        else if (grassNumbers.Contains(number))
        {
            return "grass_floor";
        }
    }
    else if (name.StartsWith("Museum_"))
    {
        return "stone_floor";
    }
    else if (name.StartsWith("rock_") || name.StartsWith("rock_auto"))
    {
        int number = -1;
        if (name.StartsWith("rock_"))
        {
            if (int.TryParse(name.Substring("rock_".Length), out number) && (new HashSet<int> { 0, 1, 10, 11, 17, 18, 39, 40, 41, 42, 48, 49, 50, 51, 52 }).Contains(number))
            {
                return "grass_floor";
            }
            else if (woodNumbers.Contains(number))
            {
                return "wood_floor";
            }
            else if (gravelNumbers.Contains(number))
            {
                return "gravel_floor";
            }
        }
        else if (name.StartsWith("rock_auto"))
        {
            if (int.TryParse(name.Substring("rock_auto".Length), out number) && (new HashSet<int> { 0, 1, 8, 9, 10, 30, 31, 32, 33, 34, 35, 36, 37, 38, 39 }).Contains(number))
            {
                return "grass_floor";
            }
            else if (new HashSet<int> { 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22, 23, 24, 25 }.Contains(number))
            {
                return "gravel_floor";
            }
            else if (new HashSet<int> { 27, 28 }.Contains(number))
            {
                return "wood_floor";
            }
        }
    }
    else if (name.StartsWith("Room_Builder"))
    {
        return "wood_floor";
    }

    // 默认情况，如果没有找到匹配项
    return "unknown";
    }

    public string GetTileTagUnderNPC(GameObject npc, Tilemap tilemap, Dictionary<Vector3Int, string> tileTags)
    {
        Vector3 worldPosition = npc.transform.position;
        Vector3Int cellPosition = tilemap.WorldToCell(worldPosition);
        if (tileTags.TryGetValue(cellPosition, out string tag))
        {
            return tag;
        }
        return null; // 如果没有找到标签，返回null或适当的默认值
    }
    
    public List<string> getTilesUnderNpc()
    {
        // tileTagUnderNpcMain 的决定
        tileTagUnderNpcMain = GetTileTagUnderNPC(gameObject, tilemapMain, tileTagsMain);
        // tileTagUnderNpcTexture 的决定
        tileTagUnderNpcTexture = GetTileTagUnderNPC(gameObject, tilemapTexture, tileTagsTexture);
        // tileTagUnderNpcBank 的决定
        tileTagUnderNpcBank = GetTileTagUnderNPC(gameObject, tilemapBank, tileTagsBank);
        // tileTagUnderNpcBar 的决定
        tileTagUnderNpcBar = GetTileTagUnderNPC(gameObject, tilemapBar, tileTagsBar);
        
        // 所有的tileTagUnderNpc存放在一个list中，并且忽略空字符串。
        List<string> allTileTagsUnderNpc = new List<string> {tileTagUnderNpcMain, tileTagUnderNpcTexture, tileTagUnderNpcBank, tileTagUnderNpcBar};
        allTileTagsUnderNpc.RemoveAll(string.IsNullOrEmpty);
        return allTileTagsUnderNpc;
    }
}
