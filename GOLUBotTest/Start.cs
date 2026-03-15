using GOLUBotHeart;

namespace GOLUBotTest;

public class Start{
    public static int Main(string[] Args){
        BOT.Start("Test");
        
        BOT.Cycle();
        
        BOT.Stop();
        
        return 0;
    }
}