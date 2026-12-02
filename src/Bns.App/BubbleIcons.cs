using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using Bns.Core;

namespace Bns.App;

internal static class BubbleIcons
{
    internal static readonly (string Id,string Name)[] BuiltIns=[
        (BubbleIconChoice.Default,"原人物"),("translate","紫色翻译"),("chat","青色对话"),("lightning","橙色闪电")];
    private const int Side=512;
    private static string IconDirectory=>Path.Combine(Settings.DirectoryPath,"icons");

    internal static Bitmap Load(string? id,string? file,out bool fellBack)
    {
        fellBack=false;var selected=BubbleIconChoice.Normalize(id,file);
        if(selected==BubbleIconChoice.Custom){
            try{using var stream=File.OpenRead(ManagedPath(file!));using var source=Image.FromStream(stream);return Square(source);}
            catch(Exception e) when(e is IOException or UnauthorizedAccessException or ArgumentException or OutOfMemoryException){fellBack=true;selected=BubbleIconChoice.Default;}
        }
        else if(selected!=id)fellBack=true;
        return BuiltIn(selected);
    }

    internal static Bitmap BuiltIn(string id)
    {
        if(id==BubbleIconChoice.Default){
            using var stream=typeof(BubbleIcons).Assembly.GetManifestResourceStream("Bns.App.avatar.png")??throw new InvalidOperationException("找不到原人物图标。");
            using var source=Image.FromStream(stream);return new Bitmap(source);
        }
        var result=new Bitmap(Side,Side,PixelFormat.Format32bppArgb);
        using var g=Graphics.FromImage(result);g.SmoothingMode=SmoothingMode.AntiAlias;
        var color=id=="chat"?Color.FromArgb(19,156,157):id=="lightning"?Color.FromArgb(245,146,46):Ui.Accent;
        using var background=new SolidBrush(color);g.FillEllipse(background,0,0,Side,Side);
        if(id=="chat"){
            using var bubble=Shapes.Rounded(new RectangleF(100,126,312,220),55);g.FillPath(Brushes.White,bubble);
            g.FillPolygon(Brushes.White,[new Point(156,326),new Point(151,396),new Point(237,326)]);
            using var dot=new SolidBrush(color);foreach(var x in new[]{178,256,334})g.FillEllipse(dot,x-14,222,28,28);
        }else if(id=="lightning"){
            g.FillPolygon(Brushes.White,[new Point(291,72),new Point(137,283),new Point(241,283),new Point(214,440),new Point(380,215),new Point(275,215)]);
        }else{
            using var font=new Font("Microsoft YaHei UI",210,FontStyle.Bold,GraphicsUnit.Pixel);
            using var format=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center};
            g.DrawString("译",font,Brushes.White,new RectangleF(0,0,512,500),format);
        }
        return result;
    }

    internal static byte[] Import(string path)
    {
        using var stream=File.OpenRead(path);
        if(stream.Length>10*1024*1024)throw new ArgumentException("图片不能超过 10 MB，请先缩小后重试。");
        try{
            using var source=Image.FromStream(stream,true,true);
            if(source.Width>8192||source.Height>8192||(long)source.Width*source.Height>32_000_000)
                throw new ArgumentException("图片尺寸过大，请先缩小至 8192 像素以内。");
            // Respect camera/phone orientation before the center crop; omit all metadata from the saved PNG.
            if(source.PropertyIdList.Contains(0x112)){
                var value=source.GetPropertyItem(0x112)?.Value;
                if(value is {Length:>=2})source.RotateFlip(BitConverter.ToUInt16(value,0) switch{
                    2=>RotateFlipType.RotateNoneFlipX,3=>RotateFlipType.Rotate180FlipNone,4=>RotateFlipType.Rotate180FlipX,
                    5=>RotateFlipType.Rotate90FlipX,6=>RotateFlipType.Rotate90FlipNone,7=>RotateFlipType.Rotate270FlipX,
                    8=>RotateFlipType.Rotate270FlipNone,_=>RotateFlipType.RotateNoneFlipNone});
            }
            using var normalized=Square(source);using var output=new MemoryStream();normalized.Save(output,ImageFormat.Png);return output.ToArray();
        }catch(ArgumentException){throw new ArgumentException("无法读取图片，或图片尺寸过大。请选择有效的 PNG、JPG 或 BMP 图片（最长边不超过 8192 像素）。");}
        catch(OutOfMemoryException){throw new ArgumentException("无法读取这张图片，请换一张 PNG、JPG 或 BMP 图片。");}
    }

    internal static Bitmap FromPng(byte[] bytes){using var stream=new MemoryStream(bytes);using var source=Image.FromStream(stream);return new Bitmap(source);}
    private static Bitmap Square(Image source)
    {
        int size=Math.Min(source.Width,source.Height);var result=new Bitmap(Side,Side,PixelFormat.Format32bppArgb);
        using var g=Graphics.FromImage(result);g.CompositingMode=CompositingMode.SourceCopy;g.InterpolationMode=InterpolationMode.HighQualityBicubic;
        using var attributes=new ImageAttributes();attributes.SetWrapMode(WrapMode.TileFlipXY);
        g.DrawImage(source,new Rectangle(0,0,Side,Side),(source.Width-size)/2,(source.Height-size)/2,size,size,GraphicsUnit.Pixel,attributes);return result;
    }
    internal static Bitmap Preview(Image source)
    {
        var bitmap=new Bitmap(52,52,PixelFormat.Format32bppArgb);using var g=Graphics.FromImage(bitmap);g.SmoothingMode=SmoothingMode.AntiAlias;
        using var clip=new GraphicsPath();clip.AddEllipse(0,0,51,51);g.SetClip(clip);g.InterpolationMode=InterpolationMode.HighQualityBicubic;
        g.DrawImage(source,new Rectangle(0,0,52,52));return bitmap;
    }
    internal static string Store(byte[] png)
    {
        Directory.CreateDirectory(IconDirectory);var name=Guid.NewGuid().ToString("N")+".png";var path=ManagedPath(name);
        try{File.WriteAllBytes(path,png);return name;}catch{TryDelete(name);throw;}
    }
    private static string ManagedPath(string name)=>BubbleIconChoice.IsManagedFile(name)?Path.Combine(IconDirectory,name):throw new ArgumentException("图片配置无效，请重新导入图片。");
    internal static void TryDelete(string name){try{File.Delete(ManagedPath(name));}catch{}}
}

internal sealed class BubbleIconPicker:FlowLayoutPanel
{
    private readonly Dictionary<string,RadioButton> options=[];
    private readonly Label hint=new(){AutoSize=true,ForeColor=Ui.Muted,MaximumSize=new Size(430,0)};
    internal string SelectedId {get;private set;}
    internal string CustomFile {get;}
    internal byte[]? PendingPng {get;private set;}
    internal BubbleIconPicker(Settings settings)
    {
        AutoSize=true;AutoSizeMode=AutoSizeMode.GrowAndShrink;WrapContents=true;FlowDirection=FlowDirection.TopDown;
        CustomFile=BubbleIconChoice.IsManagedFile(settings.BubbleCustomFile)?settings.BubbleCustomFile:"";
        SelectedId=BubbleIconChoice.Normalize(settings.BubbleIconId,CustomFile);
        var gallery=new FlowLayoutPanel{AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,WrapContents=true,MaximumSize=new Size(470,0),Margin=new Padding(0)};
        void Option(string id,string name,Image image,bool available=true){
            var button=new RadioButton{Text=name,Image=BubbleIcons.Preview(image),Appearance=Appearance.Button,TextAlign=ContentAlignment.BottomCenter,
                ImageAlign=ContentAlignment.TopCenter,TextImageRelation=TextImageRelation.ImageAboveText,Size=new Size(83,86),Padding=new Padding(4),
                Margin=new Padding(0,0,6,6),FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand,Enabled=available,AccessibleName="悬浮图标："+name};
            button.FlatAppearance.BorderColor=Ui.Line;button.FlatAppearance.CheckedBackColor=Color.FromArgb(234,235,255);
            button.CheckedChanged+=(_,_)=>{if(button.Checked){SelectedId=id;UpdateHint();}};options[id]=button;gallery.Controls.Add(button);
        }
        foreach(var (id,name) in BubbleIcons.BuiltIns){using var image=BubbleIcons.BuiltIn(id);Option(id,name,image);}
        using(var image=BubbleIcons.Load(BubbleIconChoice.Custom,CustomFile,out bool missing)){
            Option(BubbleIconChoice.Custom,"本地图片",image,!missing);
            if(missing&&SelectedId==BubbleIconChoice.Custom)SelectedId=BubbleIconChoice.Default;
        }
        options[SelectedId].Checked=true;
        var actions=new FlowLayoutPanel{AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,Margin=new Padding(0)};
        actions.Controls.AddRange([Ui.Button("导入本地图片…",Import),Ui.Button("恢复原人物",()=>options[BubbleIconChoice.Default].Checked=true)]);
        Controls.Add(gallery);Controls.Add(actions);Controls.Add(hint);UpdateHint();
        SizeChanged+=(_,_)=>{gallery.MaximumSize=new Size(Math.Max(110,ClientSize.Width),0);hint.MaximumSize=new Size(Math.Max(110,ClientSize.Width-8),0);};
    }
    private void UpdateHint()=>hint.Text="保存后更换悬浮球。PNG / JPG / BMP，最大 10 MB，自动居中裁切为圆形；图片只保存在本机。";
    private void Import()
    {
        using var dialog=new OpenFileDialog{Title="选择悬浮图标（仅保存在本机）",Filter="图片文件|*.png;*.jpg;*.jpeg;*.bmp",CheckFileExists=true};
        if(dialog.ShowDialog(FindForm())!=DialogResult.OK)return;
        try{
            var bytes=BubbleIcons.Import(dialog.FileName);using var image=BubbleIcons.FromPng(bytes);var preview=BubbleIcons.Preview(image);
            var button=options[BubbleIconChoice.Custom];var old=button.Image;button.Image=preview;old?.Dispose();
            PendingPng=bytes;button.Enabled=true;button.Checked=true;UpdateHint();
        }catch(Exception e) when(e is IOException or UnauthorizedAccessException or ArgumentException){
            MessageBox.Show(FindForm(),e is ArgumentException?e.Message:"无法读取这张图片，请检查文件是否可访问。","导入图片",MessageBoxButtons.OK,MessageBoxIcon.Information);
        }
    }
    protected override void Dispose(bool disposing){if(disposing)foreach(var button in options.Values){button.Image?.Dispose();button.Image=null;}base.Dispose(disposing);}
}
