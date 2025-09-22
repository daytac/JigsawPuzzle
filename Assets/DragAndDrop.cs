using UnityEngine;
using UnityEngine.Rendering;

public class DragAndDrop : MonoBehaviour
{
    private GameObject selectedPiece;
    private int layerOrder = 1;
    private Vector3 offset;

    void Update()
    {
        // Mouse tıklamasını kontrol et
        if (Input.GetMouseButtonDown(0))
        {
            //Debug.Log("Mouse tıklandı");
            
            // Raycast ile tıklanan nesneyi algıla
            Vector3 mousePos = Input.mousePosition;
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, 10f));
            
            RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero);
            
            if (hit.collider != null)
            {
                //Debug.Log("Nesne tıklandı: " + hit.collider.gameObject.name + ", Tag: " + hit.collider.gameObject.tag);
                
                if (hit.transform.CompareTag("Puzzle"))
                {
                    PiecesScript pieceScript = hit.transform.GetComponent<PiecesScript>();
                    
                    if (pieceScript != null && !pieceScript.InRightPosition)
                    {
                        selectedPiece = hit.transform.gameObject;
                        pieceScript.Selected = true;
                        
                        // Offset hesapla (tıklama noktası ile parça pozisyonu arasındaki fark)
                        offset = selectedPiece.transform.position - worldPos;
                        
                        // Sorting order'ı güncelle
                        SortingGroup sortingGroup = selectedPiece.GetComponent<SortingGroup>();
                        if (sortingGroup != null)
                        {
                            sortingGroup.sortingOrder = layerOrder;
                            layerOrder++;
                            //Debug.Log("Sorting order güncellendi: " + layerOrder);
                        }
                        
                        //Debug.Log("Parça seçildi: " + selectedPiece.name);
                    }
                    else
                    {
                        //Debug.Log("Parça zaten doğru pozisyonda veya PiecesScript bileşeni yok");
                    }
                }
                else
                {
                    //Debug.Log("Tıklanan nesne Puzzle tag'ine sahip değil");
                }
            }
            else
            {
                //Debug.Log("Hiçbir nesneye tıklanmadı");
            }
        }

        // Mouse bırakıldığında
        if (Input.GetMouseButtonUp(0))
        {
            if (selectedPiece != null)
            {
                PiecesScript pieceScript = selectedPiece.GetComponent<PiecesScript>();
                if (pieceScript != null)
                {
                    pieceScript.Selected = false;
                }
                selectedPiece = null;
                //Debug.Log("Parça bırakıldı");
            }
        }

        // Parçayı sürükle
        if (selectedPiece != null)
        {
            Vector3 mousePos = Input.mousePosition;
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, 10f));
            selectedPiece.transform.position = new Vector3(worldPos.x + offset.x, worldPos.y + offset.y, 0);
        }
    }
}