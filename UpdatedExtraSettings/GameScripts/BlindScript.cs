using UnityEngine;

namespace UpdatedExtraSettings.GameScripts
{
    public class BlindScript : MonoBehaviour
    {
        private Texture2D texture;
        private Rect screenRect = new Rect(0, 0, Screen.width, Screen.height);
        private Color color;
        private float startTime, alphaValue;
        private float duration;
        private bool fadeIn;

        public void Trigger(bool enabled, float timeToFadeIn)
        {
            fadeIn = enabled;
            duration = timeToFadeIn;
            startTime = 0f;
        }
        private void Awake()
        {
            texture = new Texture2D(1, 1);
            color = Color.black;
            color.a = 0;
            texture.SetPixel(0, 0, color);
            texture.Apply();
        }
        private void OnGUI() 
        {
            int width = Screen.width;
            int height = Screen.height;
            GUI.DrawTexture(screenRect, texture);
        }
        private void Update()
        {
            if (startTime < duration)
            {
                alphaValue = fadeIn ? Mathf.Lerp(0, 1, startTime / duration) : Mathf.Lerp(1, 0, startTime / duration);
                color.a = alphaValue;
                texture.SetPixel(0, 0, color);
                texture.Apply();
                startTime += Time.deltaTime;
            }
        }
    }
}
