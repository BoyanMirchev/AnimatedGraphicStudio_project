using System.Windows.Forms;

namespace AnimatedGraphicStudio
{
    

    
    /// Панел с активиран double buffering,
    /// използван за гладко рисуване без трептене.
    
    public class DoubleBufferedPanel : Panel
    {
        public DoubleBufferedPanel()
        {
            this.DoubleBuffered = true;
            this.ResizeRedraw = true;
        }
    }
}
