using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Intructions
{
    public class MapSpacing : MonoBehaviour
    {
        public static int maxObjectDataCount = 100; // Adjust this based on your needs
        public static GameObjectData[] objectDataArray;
        public static int GameObjectDataIndex = 0;
        public struct GameObjectData
        {
            public GameObject parent;
            public Vector3 localPosition;
            public GameObject instruction;
            public int index { set; get; }

            public GameObjectData(GameObject obj, GameObject instructionGO, Vector3 localPositionInstruction)
            {
                parent = obj;
                index = GameObjectDataIndex;
                instruction = instructionGO;
                localPosition = localPositionInstruction;
                GameObjectDataIndex++;
            }
            public void UpdateIndex(int new_index) { index = new_index; }
            public void UpdateLocalPosition(Vector3 new_position) { localPosition = new_position; }
        }

        private void Awake()
        {
            objectDataArray = new GameObjectData[maxObjectDataCount];
        }

        public static GameObjectData CreateGameObjectData(GameObject main,GameObject instruc)
        {
            return new GameObjectData(main,instruc,instruc.transform.localPosition);
        }

        public static void AddGameObjectData(GameObject main, GameObject instruc, int index)
        {
            if (index >= 0 && index < maxObjectDataCount)
            {
                objectDataArray[index] = CreateGameObjectData(main, instruc);
            }
            else
            {
                print("Invalid index for GameObjectData.");
            }
        }

        public static void RemoveGameObjectData(int index)
        {
            if (index >= 0 && index < maxObjectDataCount)
            {
                GameObjectData[] newObjectDataArray = new GameObjectData[maxObjectDataCount]; ;
                // Shift elements after the deleted element to fill the gap
                int count = 0;
                for (int i = 0; i <= GameObjectDataIndex; i++)
                {
                    if (i == index) continue;
                    GameObjectData content = objectDataArray[i];
                    if (i > index) content.index = content.index - 1;
                    newObjectDataArray[count] = content;
                }
                objectDataArray = newObjectDataArray;
                GameObjectDataIndex--;
            }
            else
            {
                print("Invalid index for GameObjectData.");
            }
        }

        public static GameObjectData? GetGameObjectData(int index)
        {
            if (index >= 0 && index < maxObjectDataCount)
            {
                return objectDataArray[index];
            }
            else
            {
                print("Invalid index for GameObjectData. index: " +index );
                return null;
            }
        }
    }
}
