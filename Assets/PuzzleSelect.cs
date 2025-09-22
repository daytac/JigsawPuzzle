using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PuzzleSelect : MonoBehaviour
{
    public GameObject StartPanel;
    public GameObject puzzleContainer; // Puzzle parçalarının bulunduğu container
    public List<GameObject> puzzlePieces = new List<GameObject>(); // Puzzle parçalarının listesi

    void Start()
    {
        // Puzzle parçalarını otomatik olarak bul veya elle atama yap
        if (puzzleContainer != null)
        {
            // Container içindeki tüm puzzle parçalarını bul
            foreach (Transform child in puzzleContainer.transform)
            {
                if (child.name.StartsWith("Piece"))
                {
                    puzzlePieces.Add(child.gameObject);
                }
            }
        }
        else
        {
            Debug.LogError("Puzzle Container atanmamış!");
        }
    }

    public void SetPuzzlesPhoto(Image photo)
    {
        if (puzzlePieces.Count == 0)
        {
            Debug.LogError("Puzzle parçaları bulunamadı!");
            return;
        }

        foreach (GameObject piece in puzzlePieces)
        {
            Transform puzzleImgTransform = piece.transform.Find("PuzzleImg");
            if (puzzleImgTransform != null)
            {
                SpriteRenderer sr = puzzleImgTransform.GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    sr.sprite = photo.sprite;
                }
                else
                {
                    Debug.LogError("PuzzleImg objesinde SpriteRenderer bulunamadı: " + piece.name);
                }
            }
            else
            {
                Debug.LogError("PuzzleImg child'ı bulunamadı: " + piece.name);
            }
        }
        
        StartPanel.SetActive(false);
    }
}