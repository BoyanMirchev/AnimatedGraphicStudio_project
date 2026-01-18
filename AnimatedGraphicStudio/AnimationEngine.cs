using System;

namespace AnimatedGraphicStudio
{
    
    //  ТРИ ИМЕНА:   Боян Ангелов Мирчев
    //  Фак номер:       F113037
    

    
    /// Изчислява параметрите на анимацията при всеки тик.
    /// Няма никакви WinForms зависимости – само математика и състояние.
    
    public class AnimationEngine
    {
        private readonly AnimationState state = new AnimationState();

        private bool grow = true;
        private bool fadeDown = true;

        public AnimationState State => state;

        public void Step()
        {
            // Въртене
            state.AngleDeg += 2.0f;
            if (state.AngleDeg >= 360f) state.AngleDeg -= 360f;

            // Пулсация (scale)
            if (grow)
            {
                state.Scale += 0.01f;
                if (state.Scale >= 1.20f) grow = false;
            }
            else
            {
                state.Scale -= 0.01f;
                if (state.Scale <= 0.80f) grow = true;
            }

            // Орбитално движение
            state.OrbitAngleDeg += 3.0f;
            if (state.OrbitAngleDeg >= 360f) state.OrbitAngleDeg -= 360f;

            // Fade (alpha)
            if (fadeDown)
            {
                state.Alpha -= 0.02f;
                if (state.Alpha <= 0.35f) fadeDown = false;
            }
            else
            {
                state.Alpha += 0.02f;
                if (state.Alpha >= 1.00f) fadeDown = true;
            }
        }
    }
}
