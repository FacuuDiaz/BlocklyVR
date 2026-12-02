using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChangeMapOnLevel : MonoBehaviour
{

    public RawImage image;
    public Texture []Maps;

    public void Start()
    {
        switch (Levels.CurrentLevel)
        {
            case Levels.AllLevels.LEVEL_1:
                image.texture = Maps[0]; break;
            case Levels.AllLevels.LEVEL_2:
                image.texture = Maps[1]; break;
        }
    }


}
