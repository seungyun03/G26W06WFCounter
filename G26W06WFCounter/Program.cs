using System.IO;
namespace G26W06WFCounter;
static class Program {
    [STAThread] static int Main(string[] args) {
        ApplicationConfiguration.Initialize();
        if(args.Contains("--self-test")) return Check.Run(SelfTest.Run,args);
        Application.Run(new MainForm()); return 0;
    }
}
public class MainForm : Form {
    int count;
    readonly Label countLabel=new(){Text="0",AutoSize=true,Font=new Font("Segoe UI",24)};
    readonly PictureBox picture=new(){Width=240,Height=330,SizeMode=PictureBoxSizeMode.Zoom};
    public Button AddButton {get;}=new(){Text="증가"};
    public Button SubButton {get;}=new(){Text="감소"};
    public Button ResetButton {get;}=new(){Text="초기화"};
    public Button DealButton {get;}=new(){Text="카드 분배",AutoSize=true};
    public int Count=>count;
    public string? CardFile {get;private set;}
    public MainForm() {
        Text="6주차 - Windows Forms"; ClientSize=new Size(460,520);
        FlowLayoutPanel panel=new(){Dock=DockStyle.Fill,FlowDirection=FlowDirection.TopDown,WrapContents=false,Padding=new Padding(16)};
        panel.Controls.AddRange([countLabel,AddButton,SubButton,ResetButton]); Controls.Add(panel);
        AddButton.Click+=(_,_)=>SetCount(count+1);
        SubButton.Click+=(_,_)=>SetCount(count-1);
        ResetButton.Click+=(_,_)=>SetCount(0);
        DealButton.Click+=(_,_)=>Deal();
    }
    void SetCount(int value){count=value;countLabel.Text=$"{count}";}
    public void Deal() {
        var card=new Card(Random.Shared.Next(52));
        CardFile=Path.Combine(AppContext.BaseDirectory,"Images",card.ImageName);
        using var loaded=Image.FromFile(CardFile);
        var old=picture.Image; picture.Image=new Bitmap(loaded); old?.Dispose();
    }
    public void TestClicks() {
        // Invoke the actual Click handlers without making the form visible.
        var onClick=typeof(Button).GetMethod("OnClick",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)!;
        onClick.Invoke(AddButton,[EventArgs.Empty]); onClick.Invoke(AddButton,[EventArgs.Empty]);
        onClick.Invoke(SubButton,[EventArgs.Empty]);
        Check.That(Count==1,"counter button handlers");
        onClick.Invoke(ResetButton,[EventArgs.Empty]);
        Check.That(Count==0,"counter reset");
        onClick.Invoke(DealButton,[EventArgs.Empty]);
        Check.That(picture.Image is not null,"PictureBox image loaded by deal handler");
    }
    protected override void Dispose(bool disposing){if(disposing)picture.Image?.Dispose();base.Dispose(disposing);}
}
static class SelfTest {
    public static void Run(){
        using var form=new MainForm(); form.TestClicks();
        foreach(int n in Enumerable.Range(0,52)) {
            using var image=Image.FromFile(Path.Combine(AppContext.BaseDirectory,"Images",new Card(n).ImageName));
            Check.That(image.Width>0,$"card resource {n}");
        }
    }
}
