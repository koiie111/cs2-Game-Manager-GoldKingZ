using Game_Manager_GoldKingZ;

internal static class DomainFilterTests
{
    internal static void Run(Action<bool> check)
    {
        string[] empty = [];
        string[] whitelist = [" https://www.EXAMPLE.com/ ", "https://site.ru/allowed/", "пример.рф"];

        void CheckCase(string input, string expectedName, IReadOnlyList<string> allowed, int mode = 2)
        {
            string actualName = DomainFilter.RemoveBlockedUrls(input, mode, allowed);
            bool blockedInChat = DomainFilter.ContainsBlockedUrl(input, mode, allowed);
            if (actualName != expectedName || blockedInChat != (expectedName != input))
                throw new Exception($"Domain filter mode {mode}: '{input}' produced '{actualName}', blocked={blockedInChat}");
            check(true);
        }

        CheckCase("alexander.kaplin", "alexander.kaplin", empty);
        CheckCase("site.com123", "site.com123", empty);
        CheckCase("site.com-fake", "site.com-fake", empty);
        CheckCase("site.ru", "", empty);
        CheckCase("4ill.ru https://panel.4ill.ru/shop", "4ill.ru https://panel.4ill.ru/shop", empty);
        CheckCase("https://store.STEAMPOWERED.com/app/730", "https://store.STEAMPOWERED.com/app/730", empty);
        CheckCase("https://t.me/4ill https://discord.gg/example", "https://t.me/4ill https://discord.gg/example", empty);
        CheckCase("youtube.com and site.ru", "youtube.com and ", empty);
        CheckCase("steamcommunity.com.site.ru", "", empty);
        CheckCase("fakesteamcommunity.com", "", empty);
        CheckCase("site.ru now", " now", empty);
        CheckCase("site .ru", "site .ru", empty);
        CheckCase("site. ru", "site. ru", empty);
        CheckCase("site . ru", "site . ru", empty);
        CheckCase("gg. pro player", "gg. pro player", empty);
        CheckCase("abc.ru abc.ruzzz", " abc.ruzzz", empty);
        CheckCase("abc.ru abc.ru", " ", empty);
        CheckCase("see (www.site.RU), now", "see (), now", empty);
        CheckCase("игрок пример.рф", "игрок ", empty);
        CheckCase("https://sub.site.RU/path", "", empty);
        CheckCase("xn--e1afmkfd.xn--p1ai", "", empty);
        CheckCase("go example.com now", "go example.com now", whitelist);
        CheckCase("example.com site.ru", "example.com ", whitelist);
        CheckCase("play.example.com", "", whitelist);
        CheckCase("https://WWW.site.RU/ALLOWED/", "https://WWW.site.RU/ALLOWED/", whitelist);
        CheckCase("site.ru/allowed/extra", "", whitelist);
        CheckCase("site.ru", "", whitelist);
        CheckCase("xn--e1afmkfd.xn--p1ai/path", "xn--e1afmkfd.xn--p1ai/path", whitelist);
        CheckCase("пример.рф/path", "пример.рф/path", ["xn--e1afmkfd.xn--p1ai/path"]);
        CheckCase("site.ru", "site.ru", empty, mode: 0);
        CheckCase("site.ru", "site.ru", empty, mode: 1);
        CheckCase("site.ru", "", empty, mode: 3);
        CheckCase("192.0.2.1", "192.0.2.1", empty, mode: 3);
    }
}
