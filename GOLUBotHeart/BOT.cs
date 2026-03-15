namespace GOLUBotHeart;

public static class BOT{
    // Запускает бота
    public static void Start(string Name){
        Logger.Info("ЗАПУСК GOLUBot \"" + Name + "\"");
    }

    // Останавливает бота
    public static void Stop(){
        Logger.Info("ОСТАНОВКА БОТА...");
    }
}