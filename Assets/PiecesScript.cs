using UnityEngine;
using UnityEngine.Rendering;

public class PiecesScript : MonoBehaviour
{
    private Vector3 rightPosition;
    public bool InRightPosition;
    public bool Selected;
    public float snapDistance = 0.5f;

    void Start()
    {
        rightPosition = transform.position;
        
        // Rastgele pozisyon atama
        float randomX = Random.Range(2f, 8f);
        float randomY = Random.Range(4f,-4f);
        transform.position = new Vector3(randomX, randomY, 0);
        
        //Debug.Log("Parça başlangıç pozisyonu: " + transform.position + ", Doğru pozisyon: " + rightPosition);
    }

    void Update()
    {
        // Eğer parça doğru pozisyona yakınsa ve seçili değilse
        if (!Selected && Vector3.Distance(transform.position, rightPosition) < snapDistance)
        {
            if (!InRightPosition)
            {
                transform.position = rightPosition;
                InRightPosition = true;
                
                // Sorting order'ı sıfırla
                SortingGroup sortingGroup = GetComponent<SortingGroup>();
                if (sortingGroup != null)
                {
                    sortingGroup.sortingOrder = 0;
                }
                
                //Debug.Log("Parça doğru pozisyona yerleşti: " + gameObject.name);
            }
        }
    }
}