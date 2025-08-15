using UnityEngine;
using UnityEngine.UI;

public class ContolaSelectCharacter : MonoBehaviour
{
public GameObject panel1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
public void Bt1Onclick(){
	Image imagem = panel1.GetComponent<Image>();
 if (imagem  != null)
        {
            Debug.Log("Image component found on the panel!");
            
            
	Sprite newSprite = Resources.Load<Sprite>("ryu_player");
if (newSprite != null)
        {
            imagem.sprite = newSprite;
        }
        else
        {
            Debug.LogError("Image not found!");
        }
	
        }
        else
        {
            Debug.LogWarning("No Image component found on the panel!");
        }

	

}
public void Bt2Onclick(){
	Image imagem = panel1.GetComponent<Image>();
 if (imagem  != null)
        {
            Debug.Log("Image component found on the panel!");
            
            
	Sprite newSprite = Resources.Load<Sprite>("ken");
if (newSprite != null)
        {
            imagem.sprite = newSprite;
        }
        else
        {
            Debug.LogError("Image not found!");
        }
	
        }
        else
        {
            Debug.LogWarning("No Image component found on the panel!");
        }

	

}
}
