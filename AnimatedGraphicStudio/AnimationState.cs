namespace AnimatedGraphicStudio
{
          //     Боян Ангелов Мирчев
          //          F113037

    
    /// Данни за текущото състояние на анимацията.
    /// Този обект се подава към рендера, за да рисува според текущите параметри.
    
    public class AnimationState
    {
        public float AngleDeg { get; set; }
        public float Scale { get; set; } = 1f;

        // Орбитално движение
        public float OrbitAngleDeg { get; set; }
        public float OrbitRadius { get; set; } = 30f;

        // Fade ефект (0..1)
        public float Alpha { get; set; } = 1f;
    }
}
