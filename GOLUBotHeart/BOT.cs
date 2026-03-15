using WLO;

namespace GOLUBotHeart;

public static class BOT{
    // Запускает бота
    public static void Start(string Name){
        WL.WoowzLib.Start(new WoowzLibInfo(Name: "GOLUBot" + Name));
        
        Logger.Info("ЗАПУСК GOLUBot" + Name);
    }

    // Запускает цикл
    public static void Cycle(){
        while(true){
            WL.System.Tick.LimitFPS(1, 120, TD => {
                Logger.Warn(TD.FPS);
            });
            
            WL.WoowzLib.Update();
        }
    }

    // Останавливает бота
    public static void Stop(){
        Logger.Info("ОСТАНОВКА БОТА...");
    }
}