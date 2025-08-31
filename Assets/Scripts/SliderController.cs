using UnityEngine;

public class SliderController : MonoBehaviour
{
    public int moveSpeed = 5;
    public float minX, maxX;
    private void Update()
    {
        if (UIManager.instance.isgameoverActive || UIManager.instance.islevelclearedActive) return;
        float moveInput = Input.GetAxisRaw("Horizontal");
        float posX = Clamp(transform.position.x + moveInput * moveSpeed * Time.deltaTime, minX, maxX);
        transform.position = new Vector2(posX, transform.position.y);
    }
    float Clamp(float value, float min, float max)
    {
        float size = transform.localScale.x / 2;
        if (value - size < min) return min + size;
        if (value + size > max) return max - size;
        else return value;
    }
}
