using UnityEngine;

public class background : MonoBehaviour
{
   public Material proceduralSkybox;
public float rotationSpeed = 1f;

void Update()
{
    proceduralSkybox.SetFloat("_Rotation", proceduralSkybox.GetFloat("_Rotation") + rotationSpeed * Time.deltaTime);
}

}
