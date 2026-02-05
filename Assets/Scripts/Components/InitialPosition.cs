using UnityEngine;

namespace Components
{
    public struct InitialPosition
    {
        public Vector3 CameraPosition { get; private set; }
        public Vector3 HeroPosition { get; private set; }

        public void SetCameraAndHeroPosition(Vector3 camera, Vector3 hero)
        {
            CameraPosition = camera;
            HeroPosition = hero;
        }
    }
}