static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        var builder = Photino.Blazor.PhotinoBlazorAppBuilder.CreateDefault(args);
        builder.RootComponents.Add<App.View>("app");
        builder.Build().Run();
    }
}