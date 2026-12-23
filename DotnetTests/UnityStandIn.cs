using System;

namespace UnityEngine
{
    public static class Mathf
    {
        public static int Min(int a, int b) { return Math.Min(a, b); }
        public static int Max(int a, int b) { return Math.Max(a, b); }
    }

    public class GameObject
    {
        public T AddComponent<T>() where T : new() { return new T(); }
    }
}

namespace UnityEngine.UI
{
    public class Image
    {
        private float _fillAmount = 1;

        // Unity's Image also keeps fillAmount between 0 and 1.
        public float fillAmount
        {
            get { return _fillAmount; }
            set { _fillAmount = Math.Clamp(value, 0f, 1f); }
        }
    }
}
