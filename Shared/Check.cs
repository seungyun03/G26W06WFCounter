using System.IO;
using System.Text.Json;
namespace G26W06WFCounter;
public static class Check {
    static readonly List<string> passed=[];
    public static void That(bool condition,string label) {
        if(!condition) throw new InvalidOperationException(label);
        passed.Add(label);
    }
    public static int Run(Action tests,string[] args) {
        string? error=null;
        try { tests(); } catch(Exception ex) { error=ex.ToString(); }
        int i=Array.IndexOf(args,"--report");
        string path=i>=0 && i+1<args.Length?args[i+1]:"test-result.json";
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);
        File.WriteAllText(path,JsonSerializer.Serialize(new {success=error is null,passed,error},new JsonSerializerOptions{WriteIndented=true}));
        return error is null?0:1;
    }
}
