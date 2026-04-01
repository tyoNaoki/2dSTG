using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.STG.Game;
using UnityEngine.Tilemaps;

namespace Unity.STG.Props
{
    public class TileGround : MonoBehaviour
    {
        [SerializeField] List<GameObject> Tiles;
        [SerializeField] float Height;

        private int m_CurrentTileIndex = 1;
        private float m_CurrentLength;

        private void Start()
        {
            Tiles[1].transform.position = Tiles[0].transform.position + new Vector3(0, Height, 0);
            m_CurrentLength = Height;
            Tiles[0].SetActive(true);
            Tiles[1].SetActive(true);
        }

        private void Update()
        {
            m_CurrentLength -= -GameDirector.Instance.CurrentStageScrollVelocity.y * Time.deltaTime;

            if (m_CurrentLength < 0.0f)
            {
                ChangeTiles();
                m_CurrentLength = Height;
            }

            MoveTiles();
        }

        public void MoveTiles()
        {
            for (int i = 0; i < 4; i++)
            {
                if (!Tiles[i].activeSelf) continue;

                Tiles[i].transform.position -= -GameDirector.Instance.CurrentStageScrollVelocity * Time.deltaTime;
            }
        }

        public void ChangeTiles()
        {
            if (m_CurrentTileIndex <= 0)
            {
                Tiles[Tiles.Count - 1].SetActive(false);
            }
            else
            {
                Tiles[m_CurrentTileIndex - 1].SetActive(false);
            }

            int preIndex = m_CurrentTileIndex;

            m_CurrentTileIndex++;
            if (m_CurrentTileIndex >= Tiles.Count)
            {
                m_CurrentTileIndex = 0;
            }

            Tiles[m_CurrentTileIndex].transform.position =
                Tiles[preIndex].transform.position + new Vector3(0, Height, 0);
            Tiles[m_CurrentTileIndex].SetActive(true);
        }
    }
}
