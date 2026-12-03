using System.Text.Json;
using Bns.Core;

namespace Bns.App;

internal static class WindowMemory
{
    private static readonly string FilePath=Path.Combine(Settings.DirectoryPath,"window-layout.json");
    private static Dictionary<string,WindowPlacement> Read()
    {
        try{return JsonSerializer.Deserialize<Dictionary<string,WindowPlacement>>(File.ReadAllText(FilePath))??[];}
        catch(Exception e) when(e is IOException or UnauthorizedAccessException or JsonException){return [];}
    }
    internal static void Attach(Form form,string key)=>_=new Session(form,key);

    private sealed class Session
    {
        private readonly Form form;
        private readonly string key;
        private readonly System.Windows.Forms.Timer debounce=new(){Interval=500};
        private WindowPlacement? pending,written;
        private bool ready,disposed;
        internal Session(Form form,string key)
        {
            this.form=form;this.key=key;
            form.Shown+=(_,_)=>Restore();
            form.LocationChanged+=(_,_)=>Queue();form.SizeChanged+=(_,_)=>Queue();form.DpiChanged+=(_,_)=>Queue();
            form.ResizeEnd+=(_,_)=>{Queue();Flush();};
            form.VisibleChanged+=(_,_)=>{if(ready&&!form.Visible){Queue();Flush();}};
            form.FormClosing+=(_,_)=>{Queue();Flush();};
            form.Disposed+=(_,_)=>{disposed=true;debounce.Stop();debounce.Dispose();};
            debounce.Tick+=(_,_)=>Flush();
        }
        private void Restore()
        {
            if(ready)return;
            Read().TryGetValue(key,out var saved);
            var area=saved is {IsValid:true}?Screen.FromPoint(new Point(saved.Left,saved.Top)).WorkingArea:Screen.FromControl(form).WorkingArea;
            // Even a very small display must retain an accessible title bar and window controls.
            form.MinimumSize=new Size(Math.Min(form.MinimumSize.Width,area.Width),Math.Min(form.MinimumSize.Height,area.Height));
            var initial=new WindowPlacement(form.Left,form.Top,form.Width,form.Height,form.DeviceDpi);
            var fit=(saved is {IsValid:true}?saved:initial).Fit(area,form.MinimumSize,form.DeviceDpi);
            form.StartPosition=FormStartPosition.Manual;form.Bounds=fit.Bounds;
            if(fit.Maximized&&form.MaximizeBox)form.WindowState=FormWindowState.Maximized;
            written=saved;ready=true;Queue();
        }
        private void Queue()
        {
            if(!ready||disposed||form.IsDisposed||form.WindowState==FormWindowState.Minimized)return;
            var bounds=form.WindowState==FormWindowState.Normal?form.Bounds:form.RestoreBounds;
            if(bounds.Width<=0||bounds.Height<=0)return;
            pending=new WindowPlacement(bounds.Left,bounds.Top,bounds.Width,bounds.Height,form.DeviceDpi,form.WindowState==FormWindowState.Maximized);
            debounce.Stop();debounce.Start();
        }
        private void Flush()
        {
            if(disposed)return;debounce.Stop();
            if(pending is not {IsValid:true}||pending==written)return;
            string? temp=null;
            try{
                // Read/modify/write keeps the other window's latest layout and all API preferences intact.
                var layouts=Read();layouts[key]=pending;Directory.CreateDirectory(Settings.DirectoryPath);
                temp=FilePath+"."+Guid.NewGuid().ToString("N")+".tmp";
                File.WriteAllText(temp,JsonSerializer.Serialize(layouts,new JsonSerializerOptions{WriteIndented=true}));
                File.Move(temp,FilePath,true);written=pending;
            }catch(Exception e) when(e is IOException or UnauthorizedAccessException){
                // A read-only configuration directory must not interrupt translation or game input.
            }finally{if(temp is not null){try{File.Delete(temp);}catch{}}}
        }
    }
}
