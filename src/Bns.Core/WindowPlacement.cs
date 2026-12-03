using System.Drawing;
using System.Text.Json.Serialization;

namespace Bns.Core;

public sealed record WindowPlacement(int Left,int Top,int Width,int Height,int Dpi=96,bool Maximized=false)
{
    [JsonIgnore] public Rectangle Bounds=>new(Left,Top,Width,Height);
    [JsonIgnore] public bool IsValid=>Width is >0 and <=100_000&&Height is >0 and <=100_000
        &&Left is >=-1_000_000 and <=1_000_000&&Top is >=-1_000_000 and <=1_000_000&&Dpi is >=48 and <=768;

    public WindowPlacement Fit(Rectangle workArea,Size minimum,int currentDpi)
    {
        if(!IsValid||workArea.Width<=0||workArea.Height<=0)throw new ArgumentException("无效的窗口布局。");
        currentDpi=Math.Clamp(currentDpi,48,768);double ratio=(double)currentDpi/Dpi;
        int width=(int)Math.Clamp(Math.Round(Width*ratio),Math.Clamp(minimum.Width,1,workArea.Width),workArea.Width);
        int height=(int)Math.Clamp(Math.Round(Height*ratio),Math.Clamp(minimum.Height,1,workArea.Height),workArea.Height);
        return new(Math.Clamp(Left,workArea.Left,workArea.Right-width),Math.Clamp(Top,workArea.Top,workArea.Bottom-height),width,height,currentDpi,Maximized);
    }
}
