using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using System.Text.Json;

namespace MyFirstBot
{
    class Program
    {
        static async Task Main()
        {
            string token = await File.ReadAllTextAsync("token.txt"); // прочитали содержимое файла
            var bot = new TelegramBotClient(token);                  // передали именно содержимое
            var me = await bot.GetMe();
            Console.WriteLine($"Бот @{me.Username} запущен. Нажми Ctrl+C для остановки.");

            using var cts = new CancellationTokenSource();

            bot.StartReceiving(
                updateHandler: HandleUpdate,
                errorHandler: HandleError,
                cancellationToken: cts.Token
            );

            Console.ReadLine(); // держим программу запущенной
            cts.Cancel();
        }

            static async Task HandleUpdate(ITelegramBotClient bot, Update update, CancellationToken ct)
            {
                var message = update.Message;
                if (message == null || message.Text == null)
                    return;

                string text = message.Text;
                string reply = "";
                if (text == "/start")
                    reply = "Привет! Я эхо-бот. Напиши что-нибудь пж.";
                else if(text == "/help")
                    reply = "Напишешь что-нибудь, я это и пришлю (не распространяется на тест /start, /help and /count)";
                else if(text.Contains("/count"))
                {
                    var words = text.Replace("/count ", "").Split(new[] { ' ', ',', '.', '!', '?', ':', ';' },
        StringSplitOptions.RemoveEmptyEntries)
        .GroupBy(w => w)
        .OrderBy(g => g.Count())
        .Select(g => $"{g.Key}: {g.Count()}");
                    foreach (var word in words)
                    {
                        reply = reply + "\n" + word;
                    }

                }
            else if (text.StartsWith("/save "))
            {
                var word = text.Substring("/save ".Length).Trim(); // Trim убирает лишние пробелы

                var words = await LoadWordsAsync(DataFile);
                words.Add(word);
                await SaveWordsAsync(DataFile, words);

                reply = $"Сохранил слово: {word}";
            }
            else if (text == "/show")
            {
                var words = await LoadWordsAsync(DataFile);

                reply = words.Count == 0
                    ? "Список пока пуст. Напиши /save слово"
                    : $"Сохранённых слов: {words.Count}\n" + string.Join("\n", words);
            }
            else if (text == "/clear")
            {
                File.Delete(DataFile);
                reply = "Список имен удален";

            }
            else
                reply = "Ты написал: " + text;

                await bot.SendMessage(message.Chat.Id, reply, cancellationToken: ct);
            }

        static Task HandleError(ITelegramBotClient bot, Exception ex, CancellationToken ct)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
            return Task.CompletedTask;
        }
        const string DataFile = "words.json"; // const = значение, которое не меняется

        static async Task<List<string>> LoadWordsAsync(string path)
        {
            if (!File.Exists(path))
                return new List<string>(); // файла ещё нет — значит, список пуст

            string json = await File.ReadAllTextAsync(path);
            return JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
        }

        static async Task SaveWordsAsync(string path, List<string> words)
        {
            string json = JsonSerializer.Serialize(words);
            await File.WriteAllTextAsync(path, json);
        }
    }
}