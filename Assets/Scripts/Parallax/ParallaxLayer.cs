using UnityEngine;

// This tag is for showing class in Unity editor
[System.Serializable]
public class ParallaxLayer
{
    [SerializeField] private Transform background;
    [SerializeField] private float parallaxMultiplier;
    [SerializeField] private float imageWidthOffset = 10;

    private float imageTotalWidth;
    private float imageHalfWidth;

    public void CalculateImageWidth()
    {
        imageTotalWidth = background.GetComponent<SpriteRenderer>().bounds.size.x;
        imageHalfWidth = imageTotalWidth / 2;
    }
    

    public void Move(float distanceToMove)
    {
        background.position += new Vector3(distanceToMove * parallaxMultiplier, 0);
    }

    public void LoopBackground(float cameraLeftEdge, float cameraRightEdge)
    {
        float imageRightEdge = background.position.x + imageHalfWidth - imageWidthOffset;
        float imageLeftEdge = background.position.x - imageHalfWidth + imageWidthOffset;
        
        if (imageRightEdge < cameraLeftEdge)
        {
            background.position += new Vector3(imageTotalWidth, 0);
        }
        else if (imageLeftEdge > cameraRightEdge)
        {
            background.position += new Vector3(-imageTotalWidth, 0);
        }
    }
}
