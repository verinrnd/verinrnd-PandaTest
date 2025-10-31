using UnityEngine;

namespace RedPanda.Project
{
    public static class MaterialHelper
    {
        public static Material Grayscale { get; private set; }

        static MaterialHelper()
        {
            Grayscale = new Material(Shader.Find("Custom/UI/Grayscale"));
        }

    }
}
