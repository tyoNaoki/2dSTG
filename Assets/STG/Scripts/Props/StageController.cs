using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.STG.Game;

namespace Unity.STG.Props
{
    public class StageController : MonoBehaviour
    {
        
        public List<GameObject> Walls;
        public float wallLength;
        public GameObject ShopPrefab;
        public Vector3 SpawnShopPosition;
        public Vector3 StairCorrectPosition;

        private int wallIndex;
        private int wallPreIndex;
        private Vector3 movePosition;
        private float currentWallLength;
        private GameObject shopObject;
        private GroundGenerater Generater = null;

        private void Start()
        {
            Generater = GetComponent<GroundGenerater>();
            wallIndex = 0;
            wallPreIndex = Walls.Count - 1;
            movePosition = Walls[1].transform.position;
            currentWallLength = wallLength;
        }

        private void Update()
        {
            float scrollSpeed = GameDirector.Instance.CurrentStageScrollVelocity.y * Time.deltaTime;

            MoveWall(scrollSpeed);

            if (shopObject)
            {
                MoveShop(scrollSpeed);
            }
        }

        private void MoveWall(float scrollSpeed)
        {
            currentWallLength += scrollSpeed;

            if (currentWallLength < 0.0f)
            {
                Walls[wallIndex].transform.position = movePosition;
                wallPreIndex = wallIndex;

                if (Walls.Count <= wallIndex + 1)
                {
                    wallIndex = -1;
                }

                wallIndex += 1;


                currentWallLength = wallLength;
            }

            Walls[wallPreIndex].transform.position = Walls[wallPreIndex].transform.position + new Vector3(0, scrollSpeed, 0);
            Walls[wallIndex].transform.position = Walls[wallIndex].transform.position + new Vector3(0, scrollSpeed, 0);
        }

        private void MoveShop(float scrollSpeed)
        {
            shopObject.transform.position += new Vector3(0, scrollSpeed*1.08f,0);
        }

        public void SetActiveGenerateSwamp(bool isActive)
        {
            Generater.SetActiveGenerate(isActive);
        }

        public void SetGenerateRatio(float ratio)
        {
            Generater.SetGenerateRatio(ratio);
        }

        public void OnDisablePoisonSwamp()
        {
            Generater.DisableDamageSwampOnOutOfGameScreenn();
        }

        public void OnDestroyPoisonSwamp()
        {
            Generater.DestoryAllSwamp();
        }

        public void DestoryShop()
        {
            Destroy(shopObject);
            shopObject = null;
        }

        public void SpawnShop()
        {
            shopObject = Instantiate(ShopPrefab,SpawnShopPosition,new Quaternion());
        }

        public Vector3 GetShopPosition()
        {
            return shopObject.transform.position;
        }

        public Vector3 GetStairPosition()
        {
            if (!shopObject) return new Vector3();

            return shopObject.transform.position + StairCorrectPosition;
        }
    }
}
