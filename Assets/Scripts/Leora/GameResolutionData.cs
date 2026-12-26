using System;

namespace Playground.Leora
{
    [Serializable]
    public struct GameResolutionData
    {
        public int Width;
        public int Height;
        public bool Fullscreen;

        public GameResolutionData(int width, int height, bool fullscreen)
        {
            Width = width;
            Height = height;
            Fullscreen = fullscreen;
        }
    }
}